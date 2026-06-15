using CryptidRegistry.Domain.Cryptids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CryptidRegistry.Infrastructure.Persistence.Configurations;

public class CryptidConfiguration : IEntityTypeConfiguration<Cryptid>
{
    public void Configure(EntityTypeBuilder<Cryptid> builder)
    {
        builder.ToTable("Cryptids");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(c => c.Habitat)
            .HasMaxLength(200);
    }
}
