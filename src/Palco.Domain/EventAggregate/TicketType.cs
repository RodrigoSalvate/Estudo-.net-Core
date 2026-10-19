using Palco.Domain.Exceptions;
using Palco.Domain.Shared;

namespace Palco.Domain.EventAggregate;

public sealed class TicketType
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public Money Price { get; private set; } = null!;
    public int TotalQuantity { get; private set; }
    public int QuantitySold { get; private set; }

    public int AvailableQuantity => TotalQuantity - QuantitySold;

    private TicketType() { }

    private TicketType(string name, Money price, int quantityAvailable)
    {
        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        TotalQuantity = quantityAvailable;
        QuantitySold = 0;
    }

    public static TicketType Create(string name, Money price, int quantityAvailable)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Name cannot be empty.");
        }
        if (quantityAvailable < 0)
        {
            throw new DomainException("Quantity available cannot be negative.");
        }
        return new TicketType(name, price, quantityAvailable);
    }

    public Result Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }

        if (AvailableQuantity < quantity)
            return Result.Failure(EventErrors.NotEnoughTickets);

        QuantitySold += quantity;

        return Result.Success();
    }
}
