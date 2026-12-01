using System;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace BBAY.EntityFrameworkCore.Domains;

public class EfCoreCampaignManager_Tests : BBAYEntityFrameworkCoreTestBase
{
    private readonly CampaignManager _campaignManager;

    public EfCoreCampaignManager_Tests()
    {
        _campaignManager = GetRequiredService<CampaignManager>();
    }

    [Fact]
    public void CampaignManager_Should_Apply_Cross_Discount_Only_When_Fuel_Threshold_Is_Met()
    {
        var now = new DateTime(2026, 6, 15, 10, 0, 0);
        var rule = new CrossCampaignRule(
            Guid.NewGuid(),
            "1000 TL Yakıta Kahvede %50 İndirim",
            new Money(1000m),
            DryCategory.Coffee,
            50m,
            now.AddDays(-5),
            now.AddDays(5));

        // 1.200 TL yakıt + 160 TL kahve => 80 TL indirim
        var eligibleSale = new Sale(Guid.NewGuid(), "R-100");
        eligibleSale.AddFuelLine(Guid.NewGuid(), FuelType.Unleaded95, 1, 30m, new Money(40m));
        eligibleSale.AddDryLine(Guid.NewGuid(), "COF-1", "Filtre Kahve", DryCategory.Coffee, 2, new Money(80m));

        _campaignManager.ApplyCampaign(eligibleSale, rule, now);

        eligibleSale.TotalFuelAmount.Amount.ShouldBe(1200m);
        eligibleSale.TotalDryGrossAmount.Amount.ShouldBe(160m);
        eligibleSale.TotalDiscountAmount.Amount.ShouldBe(80m);
        eligibleSale.NetPayableAmount.Amount.ShouldBe(1280m);
        eligibleSale.AppliedCampaignRuleId.ShouldBe(rule.Id);

        // 600 TL yakıt (eşik altı) + 160 TL kahve => 0 TL indirim
        var belowThresholdSale = new Sale(Guid.NewGuid(), "R-101");
        belowThresholdSale.AddFuelLine(Guid.NewGuid(), FuelType.Diesel, 2, 15m, new Money(40m));
        belowThresholdSale.AddDryLine(Guid.NewGuid(), "COF-1", "Filtre Kahve", DryCategory.Coffee, 2, new Money(80m));

        _campaignManager.ApplyCampaign(belowThresholdSale, rule, now);

        belowThresholdSale.TotalDiscountAmount.Amount.ShouldBe(0m);
        belowThresholdSale.NetPayableAmount.Amount.ShouldBe(760m);
        belowThresholdSale.AppliedCampaignRuleId.ShouldBeNull();
    }

    [Fact]
    public void CampaignManager_Should_Throw_BusinessException_When_Campaign_Is_Expired()
    {
        var now = new DateTime(2026, 6, 15, 10, 0, 0);
        var expiredRule = new CrossCampaignRule(
            Guid.NewGuid(),
            "Süresi Dolmuş Kahve Kampanyası",
            new Money(500m),
            DryCategory.Coffee,
            50m,
            now.AddDays(-30),
            now.AddDays(-1));

        var sale = new Sale(Guid.NewGuid(), "R-EXP");
        sale.AddFuelLine(Guid.NewGuid(), FuelType.Unleaded95, 1, 25m, new Money(40m));
        sale.AddDryLine(Guid.NewGuid(), "COF-1", "Filtre Kahve", DryCategory.Coffee, 1, new Money(80m));

        var ex = Should.Throw<BusinessException>(() => _campaignManager.ApplyCampaign(sale, expiredRule, now));
        ex.Code.ShouldBe(BBAYErrorCodes.CampaignExpired);
    }
}
