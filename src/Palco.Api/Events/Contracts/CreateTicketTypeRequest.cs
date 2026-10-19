namespace Palco.Api.Events.Contracts;

public sealed record CreateTicketTypeRequest(
    string Name,
    decimal Price,
    string Currency,
    int Quantity
);
