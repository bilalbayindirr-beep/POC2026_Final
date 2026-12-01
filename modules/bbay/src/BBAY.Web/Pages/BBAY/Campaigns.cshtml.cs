using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BBAY.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BBAY.Web.Pages.BBAY;

public class CampaignsModel : BBAYPageModel
{
    private readonly ICampaignAppService _campaignAppService;

    public List<CampaignRuleDto> Campaigns { get; set; } = new();
    public bool CanCreateCampaign { get; set; }
    public bool CanManageCampaign { get; set; }
    public DateTime DefaultValidFrom { get; set; }
    public DateTime DefaultValidUntil { get; set; }

    public CampaignsModel(ICampaignAppService campaignAppService)
    {
        _campaignAppService = campaignAppService;
    }

    public async Task OnGetAsync()
    {
        var list = await _campaignAppService.GetListAsync();
        Campaigns = new List<CampaignRuleDto>(list.Items);

        CanCreateCampaign = await AuthorizationService.IsGrantedAsync(BBAYPermissions.Campaigns.Create);
        CanManageCampaign = await AuthorizationService.IsGrantedAsync(BBAYPermissions.Campaigns.Manage);

        DefaultValidFrom = DateTime.Today;
        DefaultValidUntil = DateTime.Today.AddDays(30);
    }
}
