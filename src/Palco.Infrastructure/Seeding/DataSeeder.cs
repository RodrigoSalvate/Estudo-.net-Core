using Microsoft.EntityFrameworkCore;
using Palco.Domain.EventAggregate;
using Palco.Infrastructure.Context;

namespace Palco.Infrastructure.Seeding;

/// <summary>
/// Seeds sample data THROUGH the domain factory (Event.Create / AddTicketType),
/// so invariants and value-object validation still run. Idempotent: only seeds
/// when the table is empty.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.Events.AnyAsync(ct))
            return;

        // Note: DateRange maps to 'timestamp with time zone' (Npgsql), which requires
        // DateTimes with Kind=Utc — otherwise Npgsql throws on write.
        var rock = Event.Create(
            "Rock in Palco 2026",
            new DateRange(
                new DateTime(2026, 11, 20, 20, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 20, 23, 30, 0, DateTimeKind.Utc)
            ),
            new Venue("Estádio Central", "Av. das Nações, 1000 - São Paulo", 40000)
        );
        rock.AddTicketType("Pista", new Money(250m, "BRL"), 20000);
        rock.AddTicketType("Cadeira Superior", new Money(180m, "BRL"), 8000);
        rock.AddTicketType("VIP Camarote", new Money(600m, "BRL"), 500);

        var jazz = Event.Create(
            "Noite de Jazz",
            new DateRange(
                new DateTime(2026, 12, 5, 21, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc)
            ),
            new Venue("Teatro Municipal", "Praça Ramos de Azevedo, 50 - São Paulo", 1200)
        );
        jazz.AddTicketType("Plateia", new Money(120m, "BRL"), 800);
        jazz.AddTicketType("Balcão", new Money(90m, "BRL"), 400);

        var comedy = Event.Create(
            "Stand-up Comedy Night",
            new DateRange(
                new DateTime(2026, 10, 15, 20, 30, 0, DateTimeKind.Utc),
                new DateTime(2026, 10, 15, 22, 0, 0, DateTimeKind.Utc)
            ),
            new Venue("Casa Downtown", "Rua da Alegria, 321 - São Paulo", 600)
        );
        comedy.AddTicketType("Mesa (4 lugares)", new Money(400m, "BRL"), 100);
        comedy.AddTicketType("Individual", new Money(110m, "BRL"), 200);

        db.Events.AddRange(rock, jazz, comedy);
        await db.SaveChangesAsync(ct);
    }
}
