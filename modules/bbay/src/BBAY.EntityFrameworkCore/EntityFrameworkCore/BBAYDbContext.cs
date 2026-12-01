using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BBAY.EntityFrameworkCore;

[ConnectionStringName(BBAYDbProperties.ConnectionStringName)]
public class BBAYDbContext : AbpDbContext<BBAYDbContext>, IBBAYDbContext
{
    public DbSet<Sale> Sales { get; set; }
    public DbSet<CrossCampaignRule> CrossCampaignRules { get; set; }
    public DbSet<DailyShiftSummary> DailyShiftSummaries { get; set; }

    public BBAYDbContext(DbContextOptions<BBAYDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureBBAY();
    }
}
