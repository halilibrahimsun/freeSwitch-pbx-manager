using Microsoft.EntityFrameworkCore;
using PbxManager.Application.Abstractions;
using PbxManager.Domain.Entities;
using PbxManager.Persistence;

namespace PbxManager.Api.Seeding;

public static class DbSeeder
{
    public static async Task SeedDefaultDataAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PbxDbContext>();
        await dbContext.Database.MigrateAsync();

        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        if (!await dbContext.Users.AnyAsync())
        {
            dbContext.Users.Add(new User
            {
                Username = "admin",
                PasswordHash = passwordHasher.Hash("ChangeMe123!"),
                FullName = "System Administrator",
                Email = "admin@local",
                RoleId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        }

        if (!await dbContext.Extensions.AnyAsync())
        {
            dbContext.Extensions.AddRange(
                new Extension
                {
                    ExtensionNumber = "1000",
                    Password = "1234",
                    DisplayName = "Operator",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Extension
                {
                    ExtensionNumber = "1001",
                    Password = "1234",
                    DisplayName = "Destek",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
        }

        if (!await dbContext.Queues.AnyAsync())
        {
            dbContext.Queues.Add(new Domain.Entities.Queue
            {
                QueueName = "support",
                Strategy = "round-robin",
                Timeout = 30,
                MaxWaitTime = 300,
                IsActive = true
            });
        }

        await dbContext.SaveChangesAsync();
    }
}
