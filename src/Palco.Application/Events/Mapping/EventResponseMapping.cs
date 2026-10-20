using Palco.Application.Events.Contracts;
using Palco.Domain.EventAggregate;

namespace Palco.Application.Events.Mapping;

public static class EventResponseMapping
{
    public static EventResponse ToResponse(this Event e) =>
        new(
            e.Id,
            e.Name,
            e.DateRange.Start,
            e.DateRange.End,
            e.Venue.Name,
            e.TicketTypes.Select(t => t.ToResponse()).ToList()
        );

    public static EventSummaryResponse ToSummaryResponse(this Event e) =>
        new(e.Id, e.Name, e.DateRange.Start, e.DateRange.End, e.Venue.Name);
}
