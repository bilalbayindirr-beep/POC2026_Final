using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.DependencyInjection;
using Volo.Abp.Modularity;

namespace BBAY.EntityFrameworkCore;

[DependsOn(
    typeof(BBAYDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class BBAYEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<BBAYDbContext>(options =>
        {
            options.AddDefaultRepositories<IBBAYDbContext>(includeAllEntities: false);
        });

        Configure<AbpEntityOptions>(options =>
        {
            options.Entity<Sale>(saleOptions =>
            {
                saleOptions.DefaultWithDetailsFunc = query => query
                    .Include(x => x.FuelLines)
                    .Include(x => x.DryLines);
            });
        });
    }
}
