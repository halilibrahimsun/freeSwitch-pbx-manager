using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Options;
using PbxManager.Application.Abstractions;

namespace PbxManager.Infrastructure.FreeSwitch;

public sealed class FreeSwitchCommandService(IOptions<FreeSwitchOptions> options) : IFreeSwitchCommandService
{
    private readonly FreeSwitchOptions _options = options.Value;

    public Task OriginateAsync(string caller, string callee, CancellationToken cancellationToken = default) =>
        _options.Enabled ? SendApiAsync($"originate user/{caller} user/{callee}", cancellationToken) : Task.CompletedTask;

    public Task AnswerAsync(string uuid, CancellationToken cancellationToken = default) =>
        _options.Enabled ? SendApiAsync($"uuid_answer {uuid}", cancellationToken) : Task.CompletedTask;

    public Task HangupAsync(string uuid, CancellationToken cancellationToken = default) =>
        _options.Enabled ? SendApiAsync($"uuid_kill {uuid}", cancellationToken) : Task.CompletedTask;

    public Task TransferAsync(string uuid, string destination, CancellationToken cancellationToken = default) =>
        _options.Enabled ? SendApiAsync($"uuid_transfer {uuid} {destination} XML default", cancellationToken) : Task.CompletedTask;

    private async Task SendApiAsync(string command, CancellationToken cancellationToken)
    {
        using var client = new TcpClient();
        await client.ConnectAsync(_options.Host, _options.EventSocketPort, cancellationToken);
        await using var stream = client.GetStream();
        await ReadAvailableAsync(stream, cancellationToken);
        await WriteAsync(stream, $"auth {_options.Password}\n\n", cancellationToken);
        await ReadAvailableAsync(stream, cancellationToken);
        await WriteAsync(stream, $"api {command}\n\n", cancellationToken);
        await ReadAvailableAsync(stream, cancellationToken);
    }

    private static async Task WriteAsync(NetworkStream stream, string value, CancellationToken cancellationToken)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        await stream.WriteAsync(bytes, cancellationToken);
    }

    private static async Task<string> ReadAvailableAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        var buffer = new byte[8192];
        var read = await stream.ReadAsync(buffer, cancellationToken);
        return Encoding.UTF8.GetString(buffer, 0, read);
    }
}
