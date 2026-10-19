using Palco.Application.Events.Repository;
using Palco.Application.UoW;
using Palco.Domain.EventAggregate;
using Palco.Domain.Shared;

namespace Palco.Application.Events.Commands;

public record UpdateEventCommand(Guid id,
    string? Name,
    DateTime? StartDate,
    DateTime? EndDate,
    string? VenueName,
    string? VenueAddress,
    int? VenueCapacity);

public sealed class UpdateEventCommandHandler(IEventRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<Result> Handle(UpdateEventCommand cmd, CancellationToken ct)
    {
        var ev = await repository.GetByIdAsync(cmd.id, ct);

        if (ev is null)
        {
            return Result.Failure(EventErrors.EventNotFound);
        }

        if (string.IsNullOrEmpty(cmd.Name) is false)
        {
            ev.Rename(cmd.Name);
        }

        if (cmd.StartDate is not null && cmd.EndDate is not null)
        {
            ev.Reschedule(new DateRange(cmd.StartDate.Value, cmd.EndDate.Value));
        }

        if (
            cmd.VenueName is not null
            && cmd.VenueAddress is not null
            && cmd.VenueCapacity is not null
        )
        {
            ev.ChangeVenue(
                new Venue(cmd.VenueName, cmd.VenueAddress, cmd.VenueCapacity.Value)
            );
        }

        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}

