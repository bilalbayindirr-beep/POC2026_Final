using BBAY.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace BBAY.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class BBAYPageModel : AbpPageModel
{
    protected BBAYPageModel()
    {
        LocalizationResourceType = typeof(BBAYResource);
        ObjectMapperContext = typeof(BBAYWebModule);
    }
}
