using CukaiAI.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CukaiAI.Infrastructure.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(d => d.UserId)
            .IsRequired();

        builder.HasIndex(d => d.UserId);

        builder.Property(d => d.OriginalFileName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.StoragePath)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(d => d.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.DocumentType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(d => d.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(d => new { d.UserId, d.AssessmentYear });

        builder.HasIndex(d => d.Status);

        builder.Property(d => d.CreatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.Property(d => d.UpdatedAt)
            .HasDefaultValueSql("now() at time zone 'utc'");
    }
}
