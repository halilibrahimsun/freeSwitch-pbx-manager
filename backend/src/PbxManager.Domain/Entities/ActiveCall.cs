using PbxManager.Domain.Common;

namespace PbxManager.Domain.Entities;

public sealed class ActiveCall : BaseEntity
{
    public string UUID { get; set; } = string.Empty;
    public string Caller { get; set; } = string.Empty;
    public string Callee { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Ringing";
}
