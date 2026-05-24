using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PbxManager.Persistence;

public sealed class DesignTimePbxDbContextFactory : IDesignTimeDbContextFactory<PbxDbContext>
{
    public PbxDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PbxDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=PbxManager;User Id=sa;Password=Your_strong_password123;TrustServerCertificate=True;MultipleActiveResultSets=True")
            .Options;

        return new PbxDbContext(options);
    }
}
