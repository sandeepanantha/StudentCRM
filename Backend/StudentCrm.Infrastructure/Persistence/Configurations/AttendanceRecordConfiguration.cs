using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Infrastructure.Persistence.Configurations;

public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.HasKey(ar => ar.Id);

        builder.Property(ar => ar.Date)
            .IsRequired();

        builder.Property(ar => ar.Type)
            .IsRequired();
    }
}