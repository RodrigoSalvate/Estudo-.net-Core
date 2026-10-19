namespace Palco.Application.Events.Contracts;

public sealed record EventResponse(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    string VenueName,
    List<TicketTypeResponse> TicketTypes
);
