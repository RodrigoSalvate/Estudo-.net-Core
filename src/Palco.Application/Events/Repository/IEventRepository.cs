using Palco.Domain.EventAggregate;

namespace Palco.Application.Events.Repository;

public interface IEventRepository
{
    void Add(Event e);
    void Delete(Event e);

    /// <summary>Loads the aggregate (with ticket types) tracked, for commands that mutate it.</summary>
    Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Loads the aggregate (with ticket types) without tracking, for read-only queries.</summary>
    Task<Event?> GetByIdReadOnlyAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Event>> ListAsync(int skip, int take, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}
