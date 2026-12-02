using System.Threading.Tasks;
using BBAY.Localization;
using BBAY.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.UI.Navigation;

namespace BBAY.Web.Menus;

public class BBAYMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<BBAYResource>();

        var bbayMenu = new ApplicationMenuItem(
            BBAYMenus.Prefix,
            l["Menu:BBAY"],
            icon: "fas fa-gas-pump",
            order: 1)
            .RequireAuthenticated()
            .RequirePermissions(requiresAll: false, BBAYPermissions.Sales.Default, BBAYPermissions.Campaigns.Default);

        bbayMenu.AddItem(new ApplicationMenuItem(
            BBAYMenus.Simulator,
            l["Menu:BBAY.Simulator"],
            "~/BBAY",
            icon: "fas fa-cash-register",
            order: 1)
            .RequireAuthenticated()
            .RequirePermissions(BBAYPermissions.Sales.Default));

        bbayMenu.AddItem(new ApplicationMenuItem(
            BBAYMenus.Campaigns,
            l["Menu:BBAY.Campaigns"],
            "~/BBAY/Campaigns",
            icon: "fas fa-tags",
            order: 2)
            .RequireAuthenticated()
            .RequirePermissions(BBAYPermissions.Campaigns.Default));

        context.Menu.AddItem(bbayMenu);

        return Task.CompletedTask;
    }
}
