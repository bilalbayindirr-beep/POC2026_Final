using System.Collections.Generic;
using System.Threading.Tasks;
using BBAY.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BBAY.Web.Pages.BBAY;

[Authorize(BBAYPermissions.Sales.Default)]
public class IndexModel : BBAYPageModel
{
    private readonly ISaleAppService _saleAppService;
    private readonly ICampaignAppService _campaignAppService;

    public DailyShiftSummaryDto TodaySummary { get; set; } = new();
    public List<CampaignRuleDto> Campaigns { get; set; } = new();
    public List<SaleDto> RecentSales { get; set; } = new();
    public bool CanCreateSale { get; set; }
    public bool CanViewCampaigns { get; set; }

    public IndexModel(
        ISaleAppService saleAppService,
        ICampaignAppService campaignAppService)
    {
        _saleAppService = saleAppService;
        _campaignAppService = campaignAppService;
    }

    public async Task OnGetAsync()
    {
        TodaySummary = await _saleAppService.GetTodayShiftSummaryAsync();
        var campaignsResult = await _campaignAppService.GetListAsync();
        Campaigns = new List<CampaignRuleDto>(campaignsResult.Items);

        var recentResult = await _saleAppService.GetRecentListAsync(10);
        RecentSales = new List<SaleDto>(recentResult.Items);

        CanCreateSale = await AuthorizationService.IsGrantedAsync(BBAYPermissions.Sales.Create);
        CanViewCampaigns = await AuthorizationService.IsGrantedAsync(BBAYPermissions.Campaigns.Default);
    }
}
