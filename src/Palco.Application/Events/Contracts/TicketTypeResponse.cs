namespace Palco.Application.Events.Contracts;

public sealed record TicketTypeResponse(
    Guid Id,
    string Name,
    decimal Price,
    string Currency,
    int AvailableQuantity
);
