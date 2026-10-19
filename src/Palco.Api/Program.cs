using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Palco.Api.Events;
using Palco.Api.Events.Validations;
using Palco.Api.ExceptionHandlers;
using Palco.Api.HealthCheck;
using Palco.Application.Events.Repository;
using Palco.Application.Extensions;
using Palco.Application.UoW;
using Palco.Infrastructure.Context;
using Palco.Infrastructure.Events.Repository;
using Palco.Infrastructure.Seeding;
using Palco.Infrastructure.UoW;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateEventValidator>();

builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddApplication();

builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseNpgsql(builder.Configuration.GetConnectionString("Palco"))
);

var app = builder.Build();

// Dev convenience: apply pending migrations and seed sample data on startup.
// In production, migrations are a separate deploy step (see M11).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db);
}

app.UseExceptionHandler();

app.MapEventEndpoints();
app.MapHealthChecks(
    "/health",
    new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";

            var body = new HealthResponse(
                report.Status.ToString(),
                report.TotalDuration.TotalSeconds
            );

            await context.Response.WriteAsJsonAsync(body);
        },
    }
);

app.Run();
