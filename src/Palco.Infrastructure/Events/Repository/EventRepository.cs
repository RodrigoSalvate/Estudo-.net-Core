using Microsoft.EntityFrameworkCore;
using Palco.Application.Events.Repository;
using Palco.Domain.EventAggregate;
using Palco.Infrastructure.Context;

namespace Palco.Infrastructure.Events.Repository;

public sealed class EventRepository(AppDbContext db) : IEventRepository
{
    public void Add(Event e) => db.Events.Add(e);

    public void Delete(Event e) => db.Events.Remove(e);

    public Task<int> CountAsync(CancellationToken ct = default) => db.Events.CountAsync(ct);

    public Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Events.Include(e => e.TicketTypes).FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<Event>> ListAsync(
        int skip,
        int take,
        CancellationToken ct = default
    ) =>
        await db
            .Events.AsNoTracking()
            .OrderBy(e => e.DateRange.Start)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
}
