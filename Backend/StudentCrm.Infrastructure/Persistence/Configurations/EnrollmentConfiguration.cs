using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Infrastructure.Persistence.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");

        builder.HasKey(e => e.Id);

        // Duplicate enrollment prevention (natural key, per tenant).
        builder.HasIndex(e => new { e.TenantId, e.ClassSectionId, e.StudentId }).IsUnique();

        builder.Property(e => e.EnrollmentDate)
            .IsRequired();

        builder.Property(e => e.WithdrawalDate);

        builder.Property(e => e.IsActive)
            .IsRequired();

        // Configure relationships
        builder.HasOne(e => e.ClassSection)
            .WithMany()
            .HasForeignKey(e => e.ClassSectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}