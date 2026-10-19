using Palco.Application.Events.Repository;
using Palco.Application.UoW;
using Palco.Domain.EventAggregate;
using Palco.Domain.Shared;

namespace Palco.Application.Events.Commands;

public sealed record CreateEventCommand
(
    string Name,
    string VenueName,
    string VenueAddress,
    int VenueCapacity,
    DateTime StartDate,
    DateTime EndDate
);


public sealed class CreateEventCommandHandler(IEventRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<Result<Guid>> Handle(CreateEventCommand cmd, CancellationToken ct)
    {
        var ev = Event.Create(
            cmd.Name,
            new DateRange(cmd.StartDate, cmd.EndDate),
            new Venue(cmd.VenueName, cmd.VenueAddress, cmd.VenueCapacity)
        );

        repository.Add(ev);
        await unitOfWork.SaveChangesAsync(ct);
        return Result<Guid>.Success(ev.Id);
    }
}
