using Analysis.Service.Data.Configurations;
using Analysis.Service.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Analysis.Service.Data;

public sealed class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options) : base(options) { }

    public DbSet<WorkSubmissionEntity> WorkSubmissions => Set<WorkSubmissionEntity>();
    public DbSet<ReportEntity> Reports => Set<ReportEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new WorkSubmissionConfiguration());
        modelBuilder.ApplyConfiguration(new ReportConfiguration());
    }
}
