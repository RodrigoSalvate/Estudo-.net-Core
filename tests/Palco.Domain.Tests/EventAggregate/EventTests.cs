using Palco.Domain.EventAggregate;
using Palco.Domain.Exceptions;

namespace Palco.Domain.Tests.EventAggregate;

public class EventTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ComNomeVazio_LancaDomainException(string name)
    {
        Assert.Throws<DomainException>(() =>
            Event.Create(name, TestData.ValidDateRange(), TestData.ValidVenue())
        );
    }

    [Fact]
    public void Create_Valido_ComecaSemIngressos()
    {
        var ev = TestData.ValidEvent();

        Assert.Equal("Show da Banda X", ev.Name);
        Assert.Empty(ev.TicketTypes);
    }

    [Fact]
    public void AddTicketType_AdicionaNaColecao()
    {
        var ev = TestData.ValidEvent();

        ev.AddTicketType("Pista", TestData.ValidMoney(), 100);

        Assert.Single(ev.TicketTypes);
        Assert.Equal("Pista", ev.TicketTypes[0].Name);
    }

    [Fact]
    public void SellTicket_DentroDoDisponivel_AtualizaContadores()
    {
        var ev = TestData.EventWithTicketType(total: 10, out var ticketId);

        var result = ev.SellTicket(ticketId, 4);

        Assert.True(result.IsSuccess);
        Assert.Equal(4, ev.TicketTypes[0].QuantitySold);
        Assert.Equal(6, ev.TicketTypes[0].AvailableQuantity);
    }

    [Fact]
    public void SellTicket_VendendoExatamenteORestante_ZeraDisponibilidade()
    {
        var ev = TestData.EventWithTicketType(total: 5, out var ticketId);

        var result = ev.SellTicket(ticketId, 5);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, ev.TicketTypes[0].AvailableQuantity);
    }

    [Fact]
    public void SellTicket_AcimaDoDisponivel_FalhaSemAlterarEstado()
    {
        var ev = TestData.EventWithTicketType(total: 2, out var ticketId);

        var result = ev.SellTicket(ticketId, 3);

        Assert.False(result.IsSuccess);
        Assert.Equal(EventErrors.NotEnoughTickets, result.Error);
        Assert.Equal(0, ev.TicketTypes[0].QuantitySold); // ← prova que não mutou
        Assert.Equal(2, ev.TicketTypes[0].AvailableQuantity);
    }

    [Fact]
    public void SellTicket_ComTicketTypeInexistente_RetornaErro()
    {
        var ev = TestData.EventWithTicketType(total: 10, out _);

        var result = ev.SellTicket(Guid.NewGuid(), 1);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void SellTicket_ComQuantidadeNaoPositiva_LancaDomainException()
    {
        var ev = TestData.EventWithTicketType(total: 10, out var ticketId);

        Assert.Throws<DomainException>(() => ev.SellTicket(ticketId, 0));
    }
}
