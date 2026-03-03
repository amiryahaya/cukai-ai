using CukaiAI.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CukaiAI.Infrastructure.Data.Configurations;

public class TaxProfileConfiguration : IEntityTypeConfiguration<TaxProfile>
{
    public void Configure(EntityTypeBuilder<TaxProfile> builder)
    {
        builder.ToTable("tax_profiles");

        builder.HasKey(tp => tp.Id);

        builder.Property(tp => tp.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(tp => tp.UserId)
            .IsRequired();

        builder.HasIndex(tp => tp.UserId)
            .IsUnique();

        builder.Property(tp => tp.TinNumber)
            .HasMaxLength(20);

        builder.Property(tp => tp.IcNumber)
            .HasMaxLength(20);

        builder.HasIndex(tp => tp.TinNumber)
            .HasFilter("\"TinNumber\" IS NOT NULL");

        builder.HasIndex(tp => tp.IcNumber)
            .HasFilter("\"IcNumber\" IS NOT NULL");

        builder.Property(tp => tp.AssessmentType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(tp => tp.CreatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.Property(tp => tp.UpdatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");
    }
}
