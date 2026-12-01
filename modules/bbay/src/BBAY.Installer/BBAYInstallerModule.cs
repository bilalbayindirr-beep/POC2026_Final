using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace BBAY;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class BBAYInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<BBAYInstallerModule>();
        });
    }
}
