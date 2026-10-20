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

    // Tracked: the command will mutate the aggregate and SaveChanges detects the diff.
    public Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Events.Include(e => e.TicketTypes).FirstOrDefaultAsync(e => e.Id == id, ct);

    // No-tracking: read-only path, no change-tracker snapshot (less memory, faster).
    public Task<Event?> GetByIdReadOnlyAsync(Guid id, CancellationToken ct = default) =>
        db
            .Events.AsNoTracking()
            .Include(e => e.TicketTypes)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<Event>> ListAsync(
        int skip,
        int take,
        CancellationToken ct = default
    ) =>
        await db
            .Events.AsNoTracking()
            .OrderBy(e => e.DateRange.Start)
            .ThenBy(e => e.Id) // tie-breaker: stable pagination when two events start together
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
}
