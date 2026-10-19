using Palco.Application.Events.Repository;
using Palco.Application.UoW;
using Palco.Domain.EventAggregate;
using Palco.Domain.Shared;

namespace Palco.Application.Events.Commands;

public sealed record DeleteEventCommand(Guid id);

public sealed class DeleteEventCommandHandler(IEventRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<Result> Handle(DeleteEventCommand cmd, CancellationToken ct)
    {
        var ev = await repository.GetByIdAsync(cmd.id, ct);
        if (ev is null)
        {
            return Result.Failure(EventErrors.EventNotFound);
        }
        repository.Delete(ev);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
