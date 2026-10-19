namespace Palco.Application.Events.Contracts;

public sealed record EventSummaryResponse(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    string VenueName
);
