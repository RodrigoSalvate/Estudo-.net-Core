using Palco.Application.Events.Contracts;
using Palco.Application.Events.Mapping;
using Palco.Application.Events.Repository;
using Palco.Domain.EventAggregate;
using Palco.Domain.Shared;

namespace Palco.Application.Events.Queries;

public sealed record GetEventQuery(Guid Id);

public sealed class GetEventQueryHandler(IEventRepository repository)
{
    public async Task<Result<EventResponse>> Handle(GetEventQuery query, CancellationToken ct)
    {
        var ev = await repository.GetByIdReadOnlyAsync(query.Id, ct);
        if (ev is null)
        {
            return Result.Failure<EventResponse>(EventErrors.EventNotFound);
        }

        return Result.Success(ev.ToResponse());
    }
}
