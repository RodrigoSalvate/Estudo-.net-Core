using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Palco.Domain.EventAggregate;

namespace Palco.Infrastructure.Events.Configuration;

public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.ComplexProperty(
            c => c.DateRange,
            p =>
            {
                p.Property(a => a.Start).HasColumnName("DateRangeStart").IsRequired();
                p.Property(a => a.End).HasColumnName("DateRangeEnd").IsRequired();
            }
        );
        builder.ComplexProperty(
            c => c.Venue,
            p =>
            {
                p.Property(a => a.Name).HasColumnName("VenueName").IsRequired().HasMaxLength(200);
                p.Property(a => a.Address)
                    .HasColumnName("VenueAddress")
                    .IsRequired()
                    .HasMaxLength(500);
                p.Property(a => a.Capacity).HasColumnName("VenueCapacity").IsRequired();
            }
        );

        builder
            .HasMany(m => m.TicketTypes)
            .WithOne()
            .HasForeignKey("EventId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(e => e.TicketTypes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
