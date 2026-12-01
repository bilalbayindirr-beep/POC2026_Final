using Volo.Abp.Application.Services;
using POC2026.Localization;

namespace POC2026.Services;

/* Inherit your application services from this class. */
public abstract class POC2026AppService : ApplicationService
{
    protected POC2026AppService()
    {
        LocalizationResource = typeof(POC2026Resource);
    }
}