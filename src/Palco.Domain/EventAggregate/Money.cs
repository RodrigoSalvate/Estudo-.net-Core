using Palco.Domain.Exceptions;

namespace Palco.Domain.EventAggregate;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new DomainException("Amount must be greater than or equal to zero.");
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("Currency must be a valid ISO 4217 currency code.");
        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }
}
