using Localization.Resources.AbpUi;
using BBAY.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace BBAY;

[DependsOn(
    typeof(BBAYApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class BBAYHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(BBAYHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<BBAYResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
