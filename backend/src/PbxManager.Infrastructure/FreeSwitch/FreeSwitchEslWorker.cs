using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PbxManager.Application.Abstractions;
using PbxManager.Domain.Entities;

namespace PbxManager.Infrastructure.FreeSwitch;

public sealed class FreeSwitchEslWorker(
    IOptions<FreeSwitchOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<FreeSwitchEslWorker> logger) : BackgroundService
{
    private readonly FreeSwitchOptions _options = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ListenAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "FreeSWITCH ESL connection failed. Reconnecting in {Seconds}s.", _options.ReconnectSeconds);
                await Task.Delay(TimeSpan.FromSeconds(_options.ReconnectSeconds), stoppingToken);
            }
        }
    }

    private async Task ListenAsync(CancellationToken cancellationToken)
    {
        using var client = new TcpClient();
        await client.ConnectAsync(_options.Host, _options.EventSocketPort, cancellationToken);
        await using var stream = client.GetStream();
        logger.LogInformation("Connected to FreeSWITCH ESL at {Host}:{Port}", _options.Host, _options.EventSocketPort);

        _ = await ReadAsync(stream, cancellationToken);
        await WriteAsync(stream, $"auth {_options.Password}\n\n", cancellationToken);
        _ = await ReadAsync(stream, cancellationToken);
        await WriteAsync(stream, "event plain CHANNEL_CREATE CHANNEL_ANSWER CHANNEL_HANGUP_COMPLETE RECORD_STOP\n\n", cancellationToken);

        while (!cancellationToken.IsCancellationRequested)
        {
            var payload = await ReadAsync(stream, cancellationToken);
            if (!string.IsNullOrWhiteSpace(payload))
            {
                await HandleEventAsync(payload, cancellationToken);
            }
        }
    }

    private async Task HandleEventAsync(string payload, CancellationToken cancellationToken)
    {
        var headers = ParseHeaders(payload);
        if (!headers.TryGetValue("Event-Name", out var eventName))
        {
            return;
        }

        var uuid = Get(headers, "Unique-ID");
        if (string.IsNullOrWhiteSpace(uuid))
        {
            return;
        }

        using var scope = scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        if (eventName == "CHANNEL_CREATE")
        {
            var caller = Get(headers, "Caller-Caller-ID-Number") ?? "unknown";
            var callee = Get(headers, "Caller-Destination-Number") ?? "unknown";
            await unitOfWork.ActiveCalls.AddAsync(new ActiveCall { UUID = uuid, Caller = caller, Callee = callee, StartedAt = DateTime.UtcNow, Status = "Ringing" }, cancellationToken);
            await unitOfWork.CallRecords.AddAsync(new CallRecord { UUID = uuid, Caller = caller, Callee = callee, Direction = "internal", StartTime = DateTime.UtcNow, CallStatus = "Started" }, cancellationToken);
        }
        else if (eventName == "CHANNEL_ANSWER")
        {
            var record = await unitOfWork.CallRecords.FirstOrDefaultAsync(x => x.UUID == uuid, cancellationToken);
            if (record is not null)
            {
                record.AnswerTime = DateTime.UtcNow;
                record.CallStatus = "Answered";
                unitOfWork.CallRecords.Update(record);
            }
        }
        else if (eventName == "CHANNEL_HANGUP_COMPLETE")
        {
            var active = await unitOfWork.ActiveCalls.FirstOrDefaultAsync(x => x.UUID == uuid, cancellationToken);
            if (active is not null)
            {
                unitOfWork.ActiveCalls.Remove(active);
            }

            var record = await unitOfWork.CallRecords.FirstOrDefaultAsync(x => x.UUID == uuid, cancellationToken);
            if (record is not null)
            {
                record.EndTime = DateTime.UtcNow;
                record.Duration = ParseInt(Get(headers, "variable_duration"));
                record.BillDuration = ParseInt(Get(headers, "variable_billsec"));
                record.HangupCause = Get(headers, "Hangup-Cause");
                record.CallStatus = "Completed";
                unitOfWork.CallRecords.Update(record);
            }
        }
        else if (eventName == "RECORD_STOP")
        {
            await RegisterRecordingAsync(headers, unitOfWork, uuid, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static async Task RegisterRecordingAsync(Dictionary<string, string> headers, IUnitOfWork unitOfWork, string uuid, CancellationToken cancellationToken)
    {
        var path = Get(headers, "Record-File-Path") ?? Get(headers, "variable_record_file_path");
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        var record = await unitOfWork.CallRecords.FirstOrDefaultAsync(x => x.UUID == uuid, cancellationToken);
        if (record is null)
        {
            return;
        }

        record.RecordingExists = true;
        record.RecordingPath = path;
        unitOfWork.CallRecords.Update(record);
        await unitOfWork.Recordings.AddAsync(new Recording
        {
            CallRecordId = record.Id,
            FileName = Path.GetFileName(path),
            FilePath = path,
            FileSize = ParseLong(Get(headers, "variable_record_ms")),
            Duration = ParseInt(Get(headers, "variable_duration")),
            Format = "WAV"
        }, cancellationToken);
    }

    private static Dictionary<string, string> ParseHeaders(string payload) =>
        payload.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Split(':', 2))
            .Where(parts => parts.Length == 2)
            .ToDictionary(parts => parts[0].Trim(), parts => Uri.UnescapeDataString(parts[1].Trim()), StringComparer.OrdinalIgnoreCase);

    private static string? Get(Dictionary<string, string> headers, string key) => headers.TryGetValue(key, out var value) ? value : null;
    private static int ParseInt(string? value) => int.TryParse(value, out var result) ? result : 0;
    private static long ParseLong(string? value) => long.TryParse(value, out var result) ? result : 0;
    private static async Task WriteAsync(NetworkStream stream, string value, CancellationToken cancellationToken) => await stream.WriteAsync(Encoding.UTF8.GetBytes(value), cancellationToken);

    private static async Task<string> ReadAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        var buffer = new byte[16384];
        var read = await stream.ReadAsync(buffer, cancellationToken);
        return Encoding.UTF8.GetString(buffer, 0, read);
    }
}
