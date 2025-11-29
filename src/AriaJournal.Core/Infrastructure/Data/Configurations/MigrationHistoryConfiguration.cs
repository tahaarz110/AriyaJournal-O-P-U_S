// =============================================================================
// فایل: src/AriaJournal.Core/Infrastructure/Data/Configurations/MigrationHistoryConfiguration.cs
// شماره فایل: 107
// توضیح: پیکربندی جدول MigrationHistory
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AriaJournal.Core.Domain.Entities;

namespace AriaJournal.Core.Infrastructure.Data.Configurations;

/// <summary>
/// پیکربندی جدول MigrationHistory
/// </summary>
public class MigrationHistoryConfiguration : IEntityTypeConfiguration<MigrationHistory>
{
    public void Configure(EntityTypeBuilder<MigrationHistory> builder)
    {
        builder.ToTable("MigrationHistories");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Description)
            .HasMaxLength(500);

        builder.Property(m => m.ErrorMessage)
            .HasMaxLength(2000);

        builder.Property(m => m.AppliedAt)
            .HasDefaultValueSql("datetime('now')");

        // ایندکس
        builder.HasIndex(m => m.Version)
            .IsUnique();
    }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Infrastructure/Data/Configurations/MigrationHistoryConfiguration.cs
// =============================================================================