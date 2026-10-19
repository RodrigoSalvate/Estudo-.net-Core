using Palco.Api.Events.Contracts;
using Palco.Api.Extensions;
using Palco.Api.Filters;
using Palco.Application.Events.Commands;
using Palco.Application.Events.Queries;

namespace Palco.Api.Events;

public static class EventEndpoints
{
    public static IEndpointRouteBuilder MapEventEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/api/v1/events").WithTags("Events");

        group.MapGet("/", ListEvents);
        group.MapGet("/{id:guid}", GetEvent);
        group.MapPost("/", CreateEvent).AddEndpointFilter<ValidationFilter<CreateEventRequest>>();
        group
            .MapPatch("/{id:guid}", UpdateEvent)
            .AddEndpointFilter<ValidationFilter<UpdateEventRequest>>();
        group.MapDelete("/{id:guid}", DeleteEvent);

        var ticketTypes = group.MapGroup("/{id:guid}/ticket-types").WithTags("Ticket Types");
        ticketTypes
            .MapPost("/", CreateTicketType)
            .AddEndpointFilter<ValidationFilter<CreateTicketTypeRequest>>();

        return builder;
    }

    private static async Task<IResult> CreateTicketType(
        Guid id,
        CreateTicketTypeRequest request,
        CreateTicketTypeCommandHandler handler,
        CancellationToken ct
    )
    {
        var command = new CreateTicketTypeCommand(
             id,
             request.Name,
             request.Price,
             request.Currency,
             request.Quantity
         );

        var result = await handler.Handle(command, ct);

        if (result.IsFailure) return result.ToHttpResult();

        return TypedResults.Created(
            $"/api/v1/events/{id}/ticket-types/{result.Value}"
        );
    }

    private static async Task<IResult> CreateEvent(
        CreateEventRequest request,
        CreateEventCommandHandler handler,
        CancellationToken ct
    )
    {
        var command = new CreateEventCommand(
            request.Name,
            request.VenueName,
            request.VenueAddress,
            request.VenueCapacity,
            request.StartDate.UtcDateTime,
            request.EndDate.UtcDateTime
        );

        var result = await handler.Handle(command, ct);
        if (result.IsSuccess)
        {
            return TypedResults.Created($"/api/v1/events/{result.Value}");
        }

        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateEvent(
        Guid id,
        UpdateEventRequest request,
        UpdateEventCommandHandler handler,
        CancellationToken ct
    )
    {
        var command = new UpdateEventCommand(
            id,
            request.Name,
            request.StartDate?.UtcDateTime,
            request.EndDate?.UtcDateTime,
            request.VenueName,
            request.VenueAddress,
            request.VenueCapacity
        );

        var result = await handler.Handle(command, ct);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteEvent(
        Guid id,
        DeleteEventCommandHandler handler,
        CancellationToken ct
    )
    {
        var command = new DeleteEventCommand(id);

        var result = await handler.Handle(command, ct);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetEvent(
        Guid id,
        GetEventQueryHandler handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(new GetEventQuery(id), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> ListEvents(
        ListEventsQueryHandler handler,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default
    )
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        page = Math.Max(1, page);

        var result = await handler.Handle(new ListEventsQuery(page, pageSize), ct);

        return result.ToHttpResult();
    }
}
