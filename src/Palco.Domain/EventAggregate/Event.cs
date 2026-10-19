using Palco.Domain.Exceptions;
using Palco.Domain.Shared;

namespace Palco.Domain.EventAggregate;

public sealed class Event
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public DateRange DateRange { get; private set; } = null!;
    public Venue Venue { get; private set; } = null!;

    private readonly List<TicketType> _ticketTypes = [];
    public IReadOnlyList<TicketType> TicketTypes => _ticketTypes;

    private Event() { }

    private Event(string name, DateRange dateRange, Venue venue)
    {
        Id = Guid.NewGuid();
        Name = name;
        DateRange = dateRange;
        Venue = venue;
    }

    public static Event Create(string name, DateRange dateRange, Venue venue)
    {
        ValidateName(name);
        return new Event(name, dateRange, venue);
    }

    public void Rename(string name)
    {
        ValidateName(name);
        Name = name;
    }

    public void Reschedule(DateRange dateRange)
    {
        DateRange = dateRange;
    }

    public void ChangeVenue(Venue venue)
    {
        Venue = venue;
    }

    public TicketType AddTicketType(string name, Money price, int quantity)
    {
        var ticketType = TicketType.Create(name, price, quantity);
        _ticketTypes.Add(ticketType);
        return ticketType;
    }

    public Result SellTicket(Guid ticketTypeId, int quantity)
    {
        var ticketType = _ticketTypes.FirstOrDefault(t => t.Id == ticketTypeId);
        if (ticketType is null)
            return Result.Failure(EventErrors.TicketTypeNotFound);
        return ticketType.Sell(quantity);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Event name is required.");
    }
}
