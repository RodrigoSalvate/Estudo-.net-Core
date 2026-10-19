using Palco.Domain.Exceptions;

namespace Palco.Domain.EventAggregate;

public sealed record DateRange
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public DateRange(DateTime start, DateTime end)
    {
        if (start > end)
        {
            throw new DomainException("Start date must be less than or equal to end date.");
        }

        Start = start;
        End = end;
    }
}
