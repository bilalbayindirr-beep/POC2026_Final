using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using BBAY;
using BBAY.Permissions;
using BBAY.Web.Menus;
using BBAY.Web.Pages.BBAY;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using POC2026.Menus;
using Shouldly;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Security.Claims;
using Volo.Abp.SimpleStateChecking;
using Volo.Abp.UI.Navigation;
using Xunit;

namespace POC2026.Samples;

[Collection(POC2026TestConsts.CollectionDefinitionName)]
public class FuelDryIntegrationTests : POC2026TestBase
{
    private readonly ICampaignAppService _campaignAppService;
    private readonly ISaleAppService _saleAppService;

    public FuelDryIntegrationTests()
    {
        _campaignAppService = GetRequiredService<ICampaignAppService>();
        _saleAppService = GetRequiredService<ISaleAppService>();
    }

    [Fact]
    public async Task Seeded_Campaigns_And_EndToEnd_Mixed_Sale_Should_Update_Shift_Summary()
    {
        var campaigns = await _campaignAppService.GetListAsync();
        campaigns.Items.Count.ShouldBeGreaterThanOrEqualTo(3);
        campaigns.Items.Any(x => x.IsCurrentlyUsable && x.TargetDryCategory == DryCategory.Coffee).ShouldBeTrue();
        campaigns.Items.Any(x => !x.IsCurrentlyUsable && x.StatusKey == "Common:Expired").ShouldBeTrue();

        var createdSale = await _saleAppService.CreateAsync(new CreateMixedSaleDto
        {
            FuelLines = new List<CreateFuelSaleLineDto>
            {
                new() { FuelType = FuelType.Unleaded95, PumpNumber = 1, Liters = 30m, UnitPrice = 40m }
            },
            DryLines = new List<CreateDrySaleLineDto>
            {
                new() { ProductCode = "COF-01", ProductName = "Filtre Kahve", Category = DryCategory.Coffee, Quantity = 2, UnitPrice = 80m }
            }
        });

        createdSale.TotalDiscountAmount.ShouldBe(80m);
        createdSale.NetPayableAmount.ShouldBe(1280m);

        var summary = await _saleAppService.GetTodayShiftSummaryAsync();
        summary.CompletedSaleCount.ShouldBeGreaterThanOrEqualTo(1);
        summary.TotalDiscountAmount.ShouldBeGreaterThanOrEqualTo(80m);

        var newCampaign = await _campaignAppService.CreateAsync(new CreateCampaignRuleDto
        {
            Name = "800 TL Yakıta Su %50",
            MinimumFuelAmount = 800m,
            TargetDryCategory = DryCategory.Water,
            DiscountPercentage = 50m,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(30),
            IsActive = true
        });

        var simulatorHtml = await GetResponseAsStringAsync("/BBAY");
        simulatorHtml.ShouldContain("Karma");
        simulatorHtml.ShouldContain("btn-fill-campaign");
        simulatorHtml.ShouldContain(newCampaign.Id.ToString());

        var campaignsHtml = await GetResponseAsStringAsync("/BBAY/Campaigns");
        campaignsHtml.ShouldContain("1.000 TL");
        campaignsHtml.ShouldContain($"BBAY?campaignId={newCampaign.Id}");
    }

    [Fact]
    public async Task Main_Menu_Should_Be_Hidden_When_Unauthenticated_And_Visible_When_Authenticated()
    {
        var menuManager = GetRequiredService<IMenuManager>();
        var currentPrincipalAccessor = GetRequiredService<ICurrentPrincipalAccessor>();

        using (currentPrincipalAccessor.Change(new ClaimsPrincipal()))
        {
            var anonymousMenu = await menuManager.GetMainMenuAsync();
            anonymousMenu.Items.ShouldBeEmpty();
        }

        var authenticatedMenu = await menuManager.GetMainMenuAsync();
        authenticatedMenu.Items.Any(x => x.Name == POC2026Menus.Home).ShouldBeTrue();
        authenticatedMenu.Items.Any(x => x.Name == BBAYMenus.Prefix).ShouldBeTrue();
    }

    [Fact]
    public async Task Forecourt_Menu_Pages_And_Services_Should_Require_BBAY_Permissions()
    {
        typeof(IndexModel).GetCustomAttribute<AuthorizeAttribute>()?.Policy
            .ShouldBe(BBAYPermissions.Sales.Default);
        typeof(CampaignsModel).GetCustomAttribute<AuthorizeAttribute>()?.Policy
            .ShouldBe(BBAYPermissions.Campaigns.Default);
        typeof(SaleAppService).GetCustomAttribute<AuthorizeAttribute>()?.Policy
            .ShouldBe(BBAYPermissions.Sales.Default);
        typeof(CampaignAppService).GetCustomAttribute<AuthorizeAttribute>()
            .ShouldNotBeNull();

        var batchChecker = new RequirePermissionsSimpleBatchStateChecker<ApplicationMenuItem>();
        ApplicationMenuItem forecourtMenu;
        ApplicationMenuItem simulatorItem;
        ApplicationMenuItem campaignsItem;

        using (RequirePermissionsSimpleBatchStateChecker<ApplicationMenuItem>.Use(batchChecker))
        {
            var menu = new ApplicationMenu(StandardMenus.Main);
            var contributor = new BBAYMenuContributor();
            await contributor.ConfigureMenuAsync(new MenuConfigurationContext(menu, ServiceProvider));

            forecourtMenu = menu.Items.Single(x => x.Name == BBAYMenus.Prefix);
            simulatorItem = forecourtMenu.Items.Single(x => x.Name == BBAYMenus.Simulator);
            campaignsItem = forecourtMenu.Items.Single(x => x.Name == BBAYMenus.Campaigns);
        }

        forecourtMenu.StateCheckers.ShouldContain(batchChecker);
        simulatorItem.StateCheckers.ShouldContain(batchChecker);
        campaignsItem.StateCheckers.ShouldContain(batchChecker);

        var unauthorizedServices = new ServiceCollection()
            .AddSingleton<IPermissionChecker>(new DenyAllPermissionChecker())
            .BuildServiceProvider();

        var checkResult = await batchChecker.IsEnabledAsync(
            new SimpleBatchStateCheckerContext<ApplicationMenuItem>(
                unauthorizedServices,
                new[] { forecourtMenu, simulatorItem, campaignsItem }));

        checkResult[forecourtMenu].ShouldBeFalse();
        checkResult[simulatorItem].ShouldBeFalse();
        checkResult[campaignsItem].ShouldBeFalse();
    }

    private sealed class DenyAllPermissionChecker : IPermissionChecker
    {
        public Task<bool> IsGrantedAsync(string name) => Task.FromResult(false);

        public Task<bool> IsGrantedAsync(ClaimsPrincipal? claimsPrincipal, string name) => Task.FromResult(false);

        public Task<MultiplePermissionGrantResult> IsGrantedAsync(string[] names)
            => Task.FromResult(new MultiplePermissionGrantResult(names, PermissionGrantResult.Prohibited));

        public Task<MultiplePermissionGrantResult> IsGrantedAsync(ClaimsPrincipal? claimsPrincipal, string[] names)
            => Task.FromResult(new MultiplePermissionGrantResult(names, PermissionGrantResult.Prohibited));
    }
}
