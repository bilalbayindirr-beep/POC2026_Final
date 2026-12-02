using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BBAY;
using Shouldly;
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
}
