using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace BBAY;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(BBAYDomainSharedModule)
)]
public class BBAYDomainModule : AbpModule
{

}
