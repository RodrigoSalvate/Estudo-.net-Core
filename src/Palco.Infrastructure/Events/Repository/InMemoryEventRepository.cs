using Palco.Application.Events.Repository;
using Palco.Domain.EventAggregate;

namespace Palco.Infrastructure.Events.Repository;

public class InMemoryEventRepository : IEventRepository
{
    private List<Event> _events = new List<Event>()
    {
        Event.Create(
            "Show de Rock",
            new DateRange(DateTime.UtcNow, DateTime.UtcNow.AddDays(1)),
            new Venue("Estádio XYZ", "Cidade ABC", 50)
        ),
        Event.Create(
            "Peça de Teatro",
            new DateRange(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(3)),
            new Venue("Teatro Municipal", "Cidade DEF", 30)
        ),
    };

    public void Add(Event e)
    {
        _events.Add(e);
    }

    public int Count()
    {
        return _events.Count();
    }

    public void Delete(Event e)
    {
        _events.Remove(e);
    }

    public Event? GetById(Guid id)
    {
        return _events.FirstOrDefault(e => e.Id == id);
    }

    public IReadOnlyList<Event> List(int skip, int take)
    {
        return _events.Skip(skip).Take(take).ToList();
    }

    public void Update(Event e) { }
}
