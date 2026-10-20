
using Microsoft.Extensions.DependencyInjection;
using Palco.Application.Events.Commands;
using Palco.Application.Events.Queries;

namespace Palco.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateEventCommandHandler>();
        services.AddScoped<UpdateEventCommandHandler>();
        services.AddScoped<DeleteEventCommandHandler>();
        services.AddScoped<CreateTicketTypeCommandHandler>();
        services.AddScoped<GetEventQueryHandler>();
        services.AddScoped<ListEventsQueryHandler>();

        return services;
    }
}
