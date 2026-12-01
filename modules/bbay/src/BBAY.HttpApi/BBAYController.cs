using BBAY.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BBAY;

public abstract class BBAYController : AbpControllerBase
{
    protected BBAYController()
    {
        LocalizationResource = typeof(BBAYResource);
    }
}
