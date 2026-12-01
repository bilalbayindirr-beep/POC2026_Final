using Volo.Abp.Modularity;

namespace BBAY;

[DependsOn(
    typeof(BBAYDomainModule),
    typeof(BBAYTestBaseModule)
)]
public class BBAYDomainTestModule : AbpModule
{

}
