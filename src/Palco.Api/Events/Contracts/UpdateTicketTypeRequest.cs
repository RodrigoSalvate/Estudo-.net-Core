namespace Palco.Api.Events.Contracts;

public sealed record UpdateTicketTypeRequest(
    string Name,
    decimal Price,
    string Currency,
    int Quantity
);
