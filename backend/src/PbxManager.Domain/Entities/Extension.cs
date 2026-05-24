using PbxManager.Domain.Common;

namespace PbxManager.Domain.Entities;

public sealed class Extension : BaseEntity
{
    public string ExtensionNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public User? User { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<QueueAgent> QueueAgents { get; set; } = new List<QueueAgent>();
}
