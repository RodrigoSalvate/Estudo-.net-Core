using Microsoft.EntityFrameworkCore;
using Palco.Domain.EventAggregate;
using Palco.Infrastructure.Context;

namespace Palco.Infrastructure.Seeding;

/// <summary>
/// Seeds sample data THROUGH the domain factory (Event.Create / AddTicketType / SellTicket),
/// so invariants and value-object validation still run. Idempotent: only seeds
/// when the table is empty.
/// Wired via UseSeeding/UseAsyncSeeding: runs on `dotnet ef database update` and Migrate().
/// The EF tools call the sync version, the app the async one — both share BuildEvents().
/// </summary>
public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Events.Any())
            return;

        db.Events.AddRange(BuildEvents());
        db.SaveChanges();
    }

    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.Events.AnyAsync(ct))
            return;

        db.Events.AddRange(BuildEvents());
        await db.SaveChangesAsync(ct);
    }

    // Note: DateRange maps to 'timestamp with time zone' (Npgsql), which requires
    // DateTimes with Kind=Utc — otherwise Npgsql throws on write.
    private static IEnumerable<Event> BuildEvents()
    {
        var rock = Event.Create(
            "Rock in Palco 2026",
            Range(new DateTime(2026, 11, 20, 20, 0, 0, DateTimeKind.Utc), hours: 3.5),
            new Venue("Estádio Central", "Av. das Nações, 1000 - São Paulo", 40000)
        );
        rock.AddTicketType("Pista", Brl(250m), 20000);
        rock.AddTicketType("Cadeira Superior", Brl(180m), 8000);
        var rockVip = rock.AddTicketType("VIP Camarote", Brl(600m), 500);
        rock.SellTicket(rockVip.Id, 480); // quase esgotado: bom para testar disponibilidade

        var jazz = Event.Create(
            "Noite de Jazz",
            Range(new DateTime(2026, 12, 5, 21, 0, 0, DateTimeKind.Utc), hours: 3),
            new Venue("Teatro Municipal", "Praça Ramos de Azevedo, 50 - São Paulo", 1200)
        );
        jazz.AddTicketType("Plateia", Brl(120m), 800);
        jazz.AddTicketType("Balcão", Brl(90m), 400);

        var comedy = Event.Create(
            "Stand-up Comedy Night",
            Range(new DateTime(2026, 11, 7, 20, 30, 0, DateTimeKind.Utc), hours: 1.5),
            new Venue("Casa Downtown", "Rua da Alegria, 321 - São Paulo", 600)
        );
        comedy.AddTicketType("Mesa (4 lugares)", Brl(400m), 100);
        var comedyIndividual = comedy.AddTicketType("Individual", Brl(110m), 200);
        comedy.SellTicket(comedyIndividual.Id, 200); // esgotado

        var festival = Event.Create(
            "Festival de Verão",
            Range(new DateTime(2027, 1, 16, 14, 0, 0, DateTimeKind.Utc), hours: 10),
            new Venue("Parque da Cidade", "Av. Brasil, 5000 - Rio de Janeiro", 15000)
        );
        festival.AddTicketType("Inteira", Brl(320m), 10000);
        festival.AddTicketType("Meia-entrada", Brl(160m), 4000);
        festival.AddTicketType("Cortesia", Brl(0m), 200); // preço zero é válido (decisão de negócio)

        var orchestra = Event.Create(
            "Orquestra Sinfônica - Beethoven 9",
            Range(new DateTime(2027, 2, 12, 22, 0, 0, DateTimeKind.Utc), hours: 2),
            new Venue("Sala São Paulo", "Praça Júlio Prestes, 16 - São Paulo", 1500)
        );
        orchestra.AddTicketType("Coro", Brl(80m), 300);
        orchestra.AddTicketType("Plateia Central", Brl(220m), 900);

        var tech = Event.Create(
            "Palco Tech Conference",
            Range(new DateTime(2027, 3, 18, 12, 0, 0, DateTimeKind.Utc), hours: 8),
            new Venue("Centro de Convenções", "Rua dos Desenvolvedores, 42 - Belo Horizonte", 2000)
        );
        tech.AddTicketType("Early Bird", Brl(199m), 300);
        tech.AddTicketType("Regular", Brl(349m), 1500);

        // Evento recém-criado, ainda sem lotes de ingresso.
        var theater = Event.Create(
            "Hamlet - Temporada 2027",
            Range(new DateTime(2027, 4, 2, 23, 0, 0, DateTimeKind.Utc), hours: 2.5),
            new Venue("Teatro Oficina", "Rua Jaceguai, 520 - São Paulo", 350)
        );

        return [rock, jazz, comedy, festival, orchestra, tech, theater];
    }

    private static DateRange Range(DateTime start, double hours) => new(start, start.AddHours(hours));

    private static Money Brl(decimal amount) => new(amount, "BRL");
}
