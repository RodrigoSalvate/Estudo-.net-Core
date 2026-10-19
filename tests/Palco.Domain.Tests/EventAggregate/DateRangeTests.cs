using Palco.Domain.EventAggregate;
using Palco.Domain.Exceptions;

namespace Palco.Domain.Tests.EventAggregate;

public class DateRangeTests
{
    [Fact]
    public void Ctor_ComInicioDepoisDoFim_LancaDomainException()
    {
        var start = DateTime.UtcNow.AddDays(2);
        var end = DateTime.UtcNow.AddDays(1);
        Assert.Throws<DomainException>(() => new DateRange(start, end));
    }

    [Fact]
    public void Ctor_ComIntervaloValido_ExpoeInicioEFim()
    {
        var start = DateTime.UtcNow.AddDays(1);
        var end = start.AddHours(2);

        var range = new DateRange(start, end);

        Assert.Equal(start, range.Start);
        Assert.Equal(end, range.End);
    }
}
