using Palco.Domain.EventAggregate;
using Palco.Domain.Exceptions;

namespace Palco.Domain.Tests.EventAggregate;

public class VenueTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Ctor_ComCapacidadeNaoPositiva_LancaDomainException(int capacity)
    {
        Assert.Throws<DomainException>(() => new Venue("Estádio Y", "Rua Z", capacity));
    }

    [Fact]
    public void Ctor_Valido_ExpoePropriedades()
    {
        var venue = new Venue("Estádio Y", "Rua Z", 100);

        Assert.Equal("Estádio Y", venue.Name);
        Assert.Equal("Rua Z", venue.Address);
        Assert.Equal(100, venue.Capacity);
    }
}
