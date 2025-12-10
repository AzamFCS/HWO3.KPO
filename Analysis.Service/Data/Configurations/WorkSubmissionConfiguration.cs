using Analysis.Service.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Analysis.Service.Data.Configurations;

public sealed class WorkSubmissionConfiguration : IEntityTypeConfiguration<WorkSubmissionEntity>
{
    public void Configure(EntityTypeBuilder<WorkSubmissionEntity> b)
    {
        b.HasKey(x => x.Id);

        b.Property(x => x.StudentId).HasMaxLength(200);
        b.Property(x => x.StudentName).HasMaxLength(300);
        b.Property(x => x.Group).HasMaxLength(100);

        b.Property(x => x.AssignmentId).HasMaxLength(200);
        b.Property(x => x.AssignmentTitle).HasMaxLength(500);

        b.Property(x => x.FileId).HasMaxLength(200);
        b.Property(x => x.OriginalFileName).HasMaxLength(500);
        b.Property(x => x.FileSha256).HasMaxLength(128);

        b.Property(x => x.Status).HasMaxLength(50);

        b.HasMany(x => x.Reports)
            .WithOne(r => r.Work!)
            .HasForeignKey(r => r.WorkId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => new { x.AssignmentId, x.FileSha256 });
    }
}
