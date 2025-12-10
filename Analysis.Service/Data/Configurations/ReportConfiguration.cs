using Analysis.Service.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Analysis.Service.Data.Configurations;

public sealed class ReportConfiguration : IEntityTypeConfiguration<ReportEntity>
{
    public void Configure(EntityTypeBuilder<ReportEntity> b)
    {
        b.HasKey(x => x.Id);

        b.Property(x => x.Type).HasMaxLength(50);
        b.Property(x => x.Status).HasMaxLength(50);

        b.Property(x => x.Summary).HasMaxLength(2000);
        b.Property(x => x.ArtifactUri).HasMaxLength(2000);
    }
}
