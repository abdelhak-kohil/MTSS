using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MTSS.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MtssDbContext>
{
    public MtssDbContext CreateDbContext(string[] args)
    {
        var connStr = Environment.GetEnvironmentVariable("MTSS_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=mtss;Username=mtss;Password=mtss_dev_only";

        var builder = new DbContextOptionsBuilder<MtssDbContext>();
        builder
            .UseNpgsql(connStr, o => o.UseNetTopologySuite())
            .UseSnakeCaseNamingConvention();

        return new MtssDbContext(builder.Options);
    }
}
