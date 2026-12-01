using Microsoft.Extensions.Localization;
using POC2026.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace POC2026;

[Dependency(ReplaceServices = true)]
public class POC2026BrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<POC2026Resource> _localizer;

    public POC2026BrandingProvider(IStringLocalizer<POC2026Resource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];

    public override string? LogoUrl => "~/images/logo/leptonxlite/logo-light-thumbnail.png";

    public override string? LogoIconUrl => "~/images/logo/leptonxlite/logo-dark-thumbnail.png";
}