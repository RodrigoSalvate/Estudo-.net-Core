using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Palco.Api.Events;
using Palco.Api.Events.Validations;
using Palco.Api.ExceptionHandlers;
using Palco.Api.HealthCheck;
using Palco.Application.Extensions;
using Palco.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateEventValidator>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Schema and seed are NOT applied on startup: run `dotnet ef database update`
// (it applies the migrations and triggers UseSeeding). See M11 for the deploy step.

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
