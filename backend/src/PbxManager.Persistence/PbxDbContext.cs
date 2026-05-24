using Microsoft.EntityFrameworkCore;
using PbxManager.Domain.Entities;
using Queue = PbxManager.Domain.Entities.Queue;

namespace PbxManager.Persistence;

public sealed class PbxDbContext(DbContextOptions<PbxDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Extension> Extensions => Set<Extension>();
    public DbSet<CallRecord> CallRecords => Set<CallRecord>();
    public DbSet<Recording> Recordings => Set<Recording>();
    public DbSet<Queue> Queues => Set<Queue>();
    public DbSet<QueueAgent> QueueAgents => Set<QueueAgent>();
    public DbSet<ActiveCall> ActiveCalls => Set<ActiveCall>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(64).IsRequired();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.Username).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
        });

        modelBuilder.Entity<Extension>(entity =>
        {
            entity.HasIndex(x => x.ExtensionNumber).IsUnique();
            entity.Property(x => x.ExtensionNumber).HasMaxLength(12).IsRequired();
            entity.Property(x => x.Password).HasMaxLength(128).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<CallRecord>(entity =>
        {
            entity.HasIndex(x => x.UUID).IsUnique();
            entity.Property(x => x.UUID).HasMaxLength(128).IsRequired();
            entity.Property(x => x.RecordingPath).HasMaxLength(512);
        });

        modelBuilder.Entity<Recording>(entity =>
        {
            entity.HasOne(x => x.CallRecord).WithOne(x => x.Recording).HasForeignKey<Recording>(x => x.CallRecordId);
            entity.Property(x => x.FilePath).HasMaxLength(512).IsRequired();
            entity.Property(x => x.Format).HasMaxLength(16).IsRequired();
        });

        modelBuilder.Entity<QueueAgent>()
            .HasIndex(x => new { x.QueueId, x.ExtensionId })
            .IsUnique();

        modelBuilder.Entity<ActiveCall>(entity =>
        {
            entity.HasIndex(x => x.UUID).IsUnique();
            entity.Property(x => x.UUID).HasMaxLength(128).IsRequired();
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "SuperAdmin", Description = "Full system access" },
            new Role { Id = 2, Name = "Admin", Description = "PBX administration" },
            new Role { Id = 3, Name = "Supervisor", Description = "Queue and reporting access" },
            new Role { Id = 4, Name = "Agent", Description = "Agent self-service access" });
    }
}
