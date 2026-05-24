using PbxManager.Application.Abstractions;
using PbxManager.Domain.Entities;
using Queue = PbxManager.Domain.Entities.Queue;

namespace PbxManager.Persistence.Repositories;

public sealed class UnitOfWork(PbxDbContext dbContext) : IUnitOfWork
{
    public IRepository<User> Users { get; } = new EfRepository<User>(dbContext);
    public IRepository<Role> Roles { get; } = new EfRepository<Role>(dbContext);
    public IRepository<Extension> Extensions { get; } = new EfRepository<Extension>(dbContext);
    public IRepository<CallRecord> CallRecords { get; } = new EfRepository<CallRecord>(dbContext);
    public IRepository<Recording> Recordings { get; } = new EfRepository<Recording>(dbContext);
    public IRepository<Queue> Queues { get; } = new EfRepository<Queue>(dbContext);
    public IRepository<QueueAgent> QueueAgents { get; } = new EfRepository<QueueAgent>(dbContext);
    public IRepository<ActiveCall> ActiveCalls { get; } = new EfRepository<ActiveCall>(dbContext);
    public IRepository<AuditLog> AuditLogs { get; } = new EfRepository<AuditLog>(dbContext);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
