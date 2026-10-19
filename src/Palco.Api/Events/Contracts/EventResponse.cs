namespace Palco.Api.Events.Contracts;

public sealed record EventResponse(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    string VenueName,
    List<TicketTypeResponse> TicketTypes
);
