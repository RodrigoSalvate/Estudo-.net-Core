using Palco.Application.Events.Contracts;
using Palco.Domain.EventAggregate;

namespace Palco.Application.Events.Mapping;

public static class TicketTypeResponseMapping
{
    public static TicketTypeResponse ToResponse(this TicketType t) =>
        new(t.Id, t.Name, t.Price.Amount, t.Price.Currency, t.AvailableQuantity);
}
