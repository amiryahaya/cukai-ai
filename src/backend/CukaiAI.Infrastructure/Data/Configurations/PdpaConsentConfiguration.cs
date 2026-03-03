using CukaiAI.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CukaiAI.Infrastructure.Data.Configurations;

public class PdpaConsentConfiguration : IEntityTypeConfiguration<PdpaConsent>
{
    public void Configure(EntityTypeBuilder<PdpaConsent> builder)
    {
        builder.ToTable("pdpa_consents");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(c => c.DataCollectionConsent)
            .IsRequired();

        builder.Property(c => c.DataProcessingConsent)
            .IsRequired();

        builder.Property(c => c.DataStorageConsent)
            .IsRequired();

        builder.Property(c => c.ConsentedAt)
            .IsRequired();

        builder.Property(c => c.IpAddress)
            .HasMaxLength(45); // Supports IPv6

        builder.Property(c => c.CreatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.Property(c => c.UpdatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.UserId);
    }
}
