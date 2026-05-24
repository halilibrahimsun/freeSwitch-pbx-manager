namespace PbxManager.Application.Abstractions;

public interface IFreeSwitchCommandService
{
    Task OriginateAsync(string caller, string callee, CancellationToken cancellationToken = default);
    Task AnswerAsync(string uuid, CancellationToken cancellationToken = default);
    Task HangupAsync(string uuid, CancellationToken cancellationToken = default);
    Task TransferAsync(string uuid, string destination, CancellationToken cancellationToken = default);
}
