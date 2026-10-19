using Palco.Domain.EventAggregate;
using Palco.Domain.Exceptions;

namespace Palco.Domain.Tests.EventAggregate;

public class MoneyTests
{
    [Fact]
    public void Ctor_ComValorNegativo_LancaDomainException()
    {
        Assert.Throws<DomainException>(() => new Money(-1m, "BRL"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_ComMoedaVaziaOuEmBranco_LancaDomainException(string currency)
    {
        Assert.Throws<DomainException>(() => new Money(100m, currency));
    }

    [Fact]
    public void Ctor_ComMoedaMinuscula_NormalizaParaMaiuscula()
    {
        var money = new Money(100m, "brl");
        Assert.Equal("BRL", money.Currency);
    }

    [Fact]
    public void Money_ComMesmosValores_SaoIguais() // igualdade estrutural — a essência do Value Object
    {
        Assert.Equal(new Money(100m, "BRL"), new Money(100m, "BRL"));
    }
}
