using Palco.Domain.Shared;

namespace Palco.Domain.EventAggregate;

/// <summary>
/// Catalog of business errors for the Event aggregate. Centralizing them here provides
/// stable codes (clients can react to "TicketType.NotEnough") and avoids scattered strings.
/// </summary>
public static class EventErrors
{
    public static readonly Error TicketTypeNotFound = Error.NotFound(
        "Event.TicketTypeNotFound",
        "Ticket type not found for this event."
    );

    public static readonly Error NotEnoughTickets = Error.Conflict(
        "TicketType.NotEnough",
        "Not enough tickets available for the requested quantity."
    );

    public static readonly Error EventNotFound = Error.NotFound(
        "Event.NotFound",
        "Event not found."
    );
}
