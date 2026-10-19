using Palco.Domain.Exceptions;

namespace Palco.Domain.EventAggregate;

public sealed record Venue
{
    public string Name { get; }
    public string Address { get; }
    public int Capacity { get; }

    public Venue(string name, string address, int capacity)
    {
        if (capacity <= 0)
            throw new DomainException("Capacity must be greater than zero.");

        Name = name;
        Address = address;
        Capacity = capacity;
    }
}
