using BBAY;
using BBAY.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;

namespace POC2026.Data;

[ReplaceDbContext(typeof(IBBAYDbContext))]
public class POC2026DbContext : AbpDbContext<POC2026DbContext>, IBBAYDbContext
{
    public const string DbTablePrefix = "App";
    public const string DbSchema = null;

    public DbSet<Sale> Sales { get; set; }
    public DbSet<CrossCampaignRule> CrossCampaignRules { get; set; }
    public DbSet<DailyShiftSummary> DailyShiftSummaries { get; set; }

    public POC2026DbContext(DbContextOptions<POC2026DbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigurePermissionManagement();
        builder.ConfigureBlobStoring();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();

        /* Configure your own entities here */
        builder.ConfigureBBAY();
    }
}
