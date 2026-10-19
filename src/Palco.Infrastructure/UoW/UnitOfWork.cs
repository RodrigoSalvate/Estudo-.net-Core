using Palco.Application.UoW;
using Palco.Infrastructure.Context;

namespace Palco.Infrastructure.UoW;

public sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
