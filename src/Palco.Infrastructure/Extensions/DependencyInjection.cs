using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Palco.Application.Events.Repository;
using Palco.Application.UoW;
using Palco.Infrastructure.Context;
using Palco.Infrastructure.Events.Repository;
using Palco.Infrastructure.Seeding;
using Palco.Infrastructure.UoW;

namespace Palco.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString =
            configuration.GetConnectionString("Palco")
            ?? throw new InvalidOperationException("Connection string 'Palco' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                // Seeding runs as part of `dotnet ef database update` (and Migrate()),
                // so the app no longer touches the schema on startup.
                .UseSeeding((context, _) => DataSeeder.Seed((AppDbContext)context))
                .UseAsyncSeeding(
                    (context, _, ct) => DataSeeder.SeedAsync((AppDbContext)context, ct)
                )
        );

        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
