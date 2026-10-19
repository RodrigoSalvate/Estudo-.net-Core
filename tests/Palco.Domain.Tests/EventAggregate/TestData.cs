using Palco.Domain.EventAggregate;

namespace Palco.Domain.Tests.EventAggregate;

// Object Mother: cenários válidos reutilizáveis, para cada teste focar só no que ele varia.
internal static class TestData
{
    public static Money ValidMoney(decimal amount = 100m) => new(amount, "BRL");

    public static DateRange ValidDateRange() =>
        new(DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(10).AddHours(3));

    public static Venue ValidVenue(int capacity = 40_000) =>
        new("Estádio Y", "Rua Z, 100", capacity);

    public static Event ValidEvent() =>
        Event.Create("Show da Banda X", ValidDateRange(), ValidVenue());

    // Evento já com um lote de ingressos; devolve o id do lote via 'out'.
    public static Event EventWithTicketType(int total, out Guid ticketTypeId, decimal price = 100m)
    {
        var ev = ValidEvent();
        ev.AddTicketType("Pista", ValidMoney(price), total);
        ticketTypeId = ev.TicketTypes[0].Id;
        return ev;
    }
}
