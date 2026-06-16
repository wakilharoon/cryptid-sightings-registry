using CryptidRegistry.Domain.Sightings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CryptidRegistry.Infrastructure.Persistence.Configurations;

public class SightingConfiguration : IEntityTypeConfiguration<Sighting>
{
    public void Configure(EntityTypeBuilder<Sighting> builder)
    {
        builder.ToTable("Sightings");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.CryptidId)
            .IsRequired();

        builder.Property(s => s.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(s => s.ObservedAt)
            .HasConversion(
                v => v.ToUnixTimeMilliseconds(),
                v => DateTimeOffset.FromUnixTimeMilliseconds(v))
            .IsRequired();

        builder.Property(s => s.ReportedBy)
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .HasConversion(
                v => v.ToUnixTimeMilliseconds(),
                v => DateTimeOffset.FromUnixTimeMilliseconds(v))
            .IsRequired();

        // Store the enum as readable text "Verified" instead of an int 2.
        builder.Property(s => s.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        // The Coordinates value object, two columns on this same table.
        builder.ComplexProperty(s => s.Location, location =>
        {
            location.Property(c => c.Latitude)
                .HasColumnName("Latitude")
                .IsRequired();

            location.Property(c => c.Longitude)
                .HasColumnName("Longitude")
                .IsRequired();
        });

        // Optimistic concurrency token, powers ETags / If-Match.
        builder.Property<Guid>("Version")
            .IsConcurrencyToken();

        // Index for the common "all sightings of this cryptid" query.
        builder.HasIndex(s => s.CryptidId);
    }
}
