namespace Palco.Api.Events.Contracts;

public sealed record UpdateEventRequest(
    string? Name,
    DateTimeOffset? StartDate,
    DateTimeOffset? EndDate,
    string? VenueName,
    string? VenueAddress,
    int? VenueCapacity
);
