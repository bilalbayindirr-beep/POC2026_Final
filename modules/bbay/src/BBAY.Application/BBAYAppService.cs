using BBAY.Localization;
using Volo.Abp.Application.Services;

namespace BBAY;

public abstract class BBAYAppService : ApplicationService
{
    protected BBAYAppService()
    {
        LocalizationResource = typeof(BBAYResource);
        ObjectMapperContext = typeof(BBAYApplicationModule);
    }
}
