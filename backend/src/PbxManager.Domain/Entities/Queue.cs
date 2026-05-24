using PbxManager.Domain.Common;

namespace PbxManager.Domain.Entities;

public sealed class Queue : BaseEntity
{
    public string QueueName { get; set; } = string.Empty;
    public string Strategy { get; set; } = "round-robin";
    public int Timeout { get; set; } = 30;
    public int MaxWaitTime { get; set; } = 300;
    public bool IsActive { get; set; } = true;
    public ICollection<QueueAgent> Agents { get; set; } = new List<QueueAgent>();
}
