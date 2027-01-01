using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Infrastructure.Persistence.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.ToTable("Instructors");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Version)
            .HasColumnName("version")
            .HasColumnType("bigint")
            .IsConcurrencyToken();

        builder.Property(i => i.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.MiddleName)
            .HasMaxLength(100);

        builder.Property(i => i.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(i => i.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(i => i.Department)
            .HasMaxLength(100);

        // Per-tenant unique (TenantId, Email) index is defined in AppDbContext.OnModelCreating.
    }
}