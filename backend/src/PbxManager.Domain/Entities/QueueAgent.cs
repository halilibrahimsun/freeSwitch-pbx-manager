using PbxManager.Domain.Common;

namespace PbxManager.Domain.Entities;

public sealed class QueueAgent : BaseEntity
{
    public int QueueId { get; set; }
    public Queue? Queue { get; set; }
    public int ExtensionId { get; set; }
    public Extension? Extension { get; set; }
    public int Priority { get; set; }
}
