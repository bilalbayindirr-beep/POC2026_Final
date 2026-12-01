using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BBAY.EntityFrameworkCore;

[ConnectionStringName(BBAYDbProperties.ConnectionStringName)]
public interface IBBAYDbContext : IEfCoreDbContext
{
    DbSet<Sale> Sales { get; }
    DbSet<CrossCampaignRule> CrossCampaignRules { get; }
    DbSet<DailyShiftSummary> DailyShiftSummaries { get; }
}
