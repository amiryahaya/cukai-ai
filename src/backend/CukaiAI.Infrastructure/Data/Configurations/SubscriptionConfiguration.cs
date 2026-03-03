using CukaiAI.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CukaiAI.Infrastructure.Data.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("subscriptions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(s => s.UserId)
            .IsRequired();

        builder.HasIndex(s => s.UserId)
            .IsUnique();

        builder.Property(s => s.Tier)
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Ignore(s => s.IsActive);

        builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.Property(s => s.UpdatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");
    }
}
