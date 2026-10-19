using Palco.Domain.EventAggregate;
using Palco.Domain.Exceptions;

namespace Palco.Domain.Tests.EventAggregate;

public class TicketTypeTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ComNomeVazio_LancaDomainException(string name)
    {
        Assert.Throws<DomainException>(() => TicketType.Create(name, TestData.ValidMoney(), 10));
    }

    [Fact]
    public void Create_ComPrecoZero_EhPermitido() // decisão de negócio: ingresso de cortesia (grátis) é válido
    {
        var free = new Money(0m, "BRL");

        var tt = TicketType.Create("Cortesia", free, 10);

        Assert.Equal(0m, tt.Price.Amount);
    }

    [Fact]
    public void Create_ComQuantidadeNegativa_LancaDomainException()
    {
        Assert.Throws<DomainException>(() => TicketType.Create("Pista", TestData.ValidMoney(), -1));
    }

    [Fact]
    public void Create_Valido_ComecaSemVendasEComTotalCorreto()
    {
        var tt = TicketType.Create("Pista", TestData.ValidMoney(), 50);

        Assert.Equal(50, tt.TotalQuantity);
        Assert.Equal(0, tt.QuantitySold);
        Assert.Equal(50, tt.AvailableQuantity);
    }

    [Fact]
    public void Sell_ComQuantidadeNaoPositiva_LancaDomainException()
    {
        var tt = TicketType.Create("Pista", TestData.ValidMoney(), 10);
        Assert.Throws<DomainException>(() => tt.Sell(0));
    }
}
