using PbxManager.Domain.Entities;

namespace PbxManager.Application.Abstractions;

public interface IUnitOfWork
{
    IRepository<User> Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<Extension> Extensions { get; }
    IRepository<CallRecord> CallRecords { get; }
    IRepository<Recording> Recordings { get; }
    IRepository<Queue> Queues { get; }
    IRepository<QueueAgent> QueueAgents { get; }
    IRepository<ActiveCall> ActiveCalls { get; }
    IRepository<AuditLog> AuditLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
