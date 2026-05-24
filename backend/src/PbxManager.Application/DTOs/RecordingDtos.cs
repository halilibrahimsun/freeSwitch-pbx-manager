namespace PbxManager.Application.DTOs;

public sealed record RecordingDto(int Id, int CallRecordId, string FileName, string FilePath, long FileSize, int Duration, string Format, DateTime CreatedAt);
