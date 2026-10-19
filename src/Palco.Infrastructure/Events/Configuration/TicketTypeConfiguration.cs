using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Palco.Domain.EventAggregate;

namespace Palco.Infrastructure.Events.Configuration;

public sealed class TicketTypeConfiguration : IEntityTypeConfiguration<TicketType>
{
    public void Configure(EntityTypeBuilder<TicketType> builder)
    {
        builder.ToTable("TicketTypes");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
        builder.ComplexProperty(
            t => t.Price,
            price =>
            {
                price
                    .Property(p => p.Amount)
                    .HasColumnName("PriceAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();
                price
                    .Property(p => p.Currency)
                    .HasColumnName("PriceCurrency")
                    .IsRequired()
                    .HasMaxLength(3);
            }
        );
        builder.Property(t => t.TotalQuantity).IsRequired();
        builder.Property(t => t.QuantitySold).IsRequired();
        builder.Ignore(i => i.AvailableQuantity);
    }
}
