namespace Palco.Api.Events.Contracts;

public sealed record TicketTypeResponse(
    Guid Id,
    string Name,
    decimal Price,
    string Currency,
    int AvailableQuantity
);
