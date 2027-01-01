using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Infrastructure.Persistence.Configurations;

public class GradeEntryConfiguration : IEntityTypeConfiguration<GradeEntry>
{
    public void Configure(EntityTypeBuilder<GradeEntry> builder)
    {
        builder.ToTable("GradeEntries");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Version)
            .HasColumnName("version")
            .HasColumnType("bigint")
            .IsConcurrencyToken();

        builder.Property(g => g.AssignmentName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.Score);

        builder.Property(g => g.LetterGrade)
            .HasMaxLength(5);

        builder.Property(g => g.Date)
            .IsRequired();

        builder.Property(g => g.Notes)
            .HasMaxLength(500);

        // Configure relationships
        builder.HasOne(g => g.ClassSection)
            .WithMany()
            .HasForeignKey(g => g.ClassSectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}