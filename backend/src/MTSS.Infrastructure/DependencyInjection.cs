using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MTSS.Infrastructure.Persistence;
using MTSS.Infrastructure.Persistence.Seed;
using MTSS.Infrastructure.Security;

namespace MTSS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMtssInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");

        services.AddDbContext<MtssDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.UseNetTopologySuite()
                      .MigrationsAssembly(typeof(MtssDbContext).Assembly.FullName))
                   .UseSnakeCaseNamingConvention());

        services.AddSingleton<IPasswordHasherService, Argon2PasswordHasher>();
        services.AddScoped<DemoDataSeeder>();
        return services;
    }
}
