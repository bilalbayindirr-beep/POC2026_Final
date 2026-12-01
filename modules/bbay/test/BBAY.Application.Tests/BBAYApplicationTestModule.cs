using Volo.Abp.Modularity;

namespace BBAY;

[DependsOn(
    typeof(BBAYApplicationModule),
    typeof(BBAYDomainTestModule)
    )]
public class BBAYApplicationTestModule : AbpModule
{

}
