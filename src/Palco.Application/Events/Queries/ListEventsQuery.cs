using Palco.Application.Common;
using Palco.Application.Events.Contracts;
using Palco.Application.Events.Mapping;
using Palco.Application.Events.Repository;
using Palco.Domain.Shared;

namespace Palco.Application.Events.Queries;

public sealed record ListEventsQuery(int page, int pageSize);

public sealed class ListEventsQueryHandler(IEventRepository repository)
{
    public async Task<Result<PagedResult<EventSummaryResponse>>> Handle(ListEventsQuery query, CancellationToken ct)
    {
        var events = await repository.ListAsync((query.page - 1) * query.pageSize, query.pageSize, ct);
        var totalCount = await repository.CountAsync(ct);

        var result = new PagedResult<EventSummaryResponse>(
                events.Select(s => s.ToSummaryResponse()).ToList(),
                query.page,
                query.pageSize,
                totalCount
            );

        return Result.Success(result);
    }
}
