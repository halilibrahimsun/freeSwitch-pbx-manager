namespace PbxManager.Application.DTOs;

public sealed record ActiveCallDto(int Id, string UUID, string Caller, string Callee, DateTime StartedAt, string Status);
public sealed record CallRecordDto(int Id, string UUID, string Caller, string Callee, string Direction, DateTime StartTime, DateTime? EndTime, int Duration, string? HangupCause, bool RecordingExists, string CallStatus);
public sealed record OriginateCallRequest(string Caller, string Callee);
public sealed record TransferCallRequest(string Destination);
