using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace BBAY;

[DependsOn(
    typeof(BBAYApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class BBAYHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(BBAYApplicationContractsModule).Assembly,
            BBAYRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<BBAYHttpApiClientModule>();
        });

    }
}
