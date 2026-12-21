using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Infrastructure.Persistence.Configurations;

public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.ToTable("AttendanceRecords");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Date)
            .IsRequired();

        builder.Property(a => a.IsPresent)
            .IsRequired();

        builder.Property(a => a.IsExcused)
            .IsRequired();

        builder.Property(a => a.Notes)
            .HasMaxLength(500);

        // Configure relationships
        builder.HasOne(a => a.ClassSection)
            .WithMany()
            .HasForeignKey(a => a.ClassSectionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure unique index on StudentId and Date
        builder.HasIndex(a => new { a.StudentId, a.Date })
            .IsUnique();
    }
}