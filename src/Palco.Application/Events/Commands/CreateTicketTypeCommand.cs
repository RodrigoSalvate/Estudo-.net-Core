using Palco.Application.Events.Repository;
using Palco.Application.UoW;
using Palco.Domain.EventAggregate;
using Palco.Domain.Shared;

namespace Palco.Application.Events.Commands;

public sealed record CreateTicketTypeCommand(
    Guid EventId,
    string Name,
    decimal Price,
    string Currency,
    int Quantity
);

public sealed class CreateTicketTypeCommandHandler(IEventRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<Result<Guid>> Handle(CreateTicketTypeCommand cmd, CancellationToken ct)
    {
        var ev = await repository.GetByIdAsync(cmd.EventId, ct);
        if (ev is null)
        {
            return Result.Failure<Guid>(EventErrors.EventNotFound);
        }

        var created = ev.AddTicketType(
            cmd.Name,
            new Money(cmd.Price, cmd.Currency),
            cmd.Quantity
        );

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success(created.Id);
    }
}
