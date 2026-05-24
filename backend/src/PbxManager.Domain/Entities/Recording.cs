using PbxManager.Domain.Common;

namespace PbxManager.Domain.Entities;

public sealed class Recording : BaseEntity
{
    public int CallRecordId { get; set; }
    public CallRecord? CallRecord { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public int Duration { get; set; }
    public string Format { get; set; } = "WAV";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
