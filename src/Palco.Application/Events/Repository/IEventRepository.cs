using Palco.Domain.EventAggregate;

namespace Palco.Application.Events.Repository;

public interface IEventRepository
{
    void Add(Event e);
    void Delete(Event e);
    Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Event>> ListAsync(int skip, int take, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}
