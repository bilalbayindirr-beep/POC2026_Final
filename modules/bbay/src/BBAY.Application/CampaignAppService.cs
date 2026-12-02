using System;
using System.Linq;
using System.Threading.Tasks;
using BBAY.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;

namespace BBAY;

[Authorize]
public class CampaignAppService : BBAYAppService, ICampaignAppService
{
    private readonly IRepository<CrossCampaignRule, Guid> _campaignRepository;

    public CampaignAppService(IRepository<CrossCampaignRule, Guid> campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public virtual async Task<ListResultDto<CampaignRuleDto>> GetListAsync()
    {
        if (!await AuthorizationService.IsGrantedAsync(BBAYPermissions.Campaigns.Default) &&
            !await AuthorizationService.IsGrantedAsync(BBAYPermissions.Sales.Default))
        {
            throw new AbpAuthorizationException();
        }

        var rules = await _campaignRepository.GetListAsync();
        var now = Clock.Now;

        var items = rules
            .OrderByDescending(x => x.IsActive)
            .ThenByDescending(x => x.ValidUntil)
            .Select(x => MapToDto(x, now))
            .ToList();

        return new ListResultDto<CampaignRuleDto>(items);
    }

    [Authorize(BBAYPermissions.Campaigns.Create)]
    public virtual async Task<CampaignRuleDto> CreateAsync(CreateCampaignRuleDto input)
    {
        var rule = new CrossCampaignRule(
            GuidGenerator.Create(),
            input.Name,
            new Money(input.MinimumFuelAmount, BBAYConsts.DefaultCurrency),
            input.TargetDryCategory,
            input.DiscountPercentage,
            input.ValidFrom,
            input.ValidUntil,
            input.IsActive);

        await _campaignRepository.InsertAsync(rule, autoSave: true);

        return MapToDto(rule, Clock.Now);
    }

    [Authorize(BBAYPermissions.Campaigns.Manage)]
    public virtual async Task<CampaignRuleDto> ToggleActiveAsync(Guid id)
    {
        var rule = await _campaignRepository.GetAsync(id);
        rule.SetActive(!rule.IsActive);
        await _campaignRepository.UpdateAsync(rule, autoSave: true);

        return MapToDto(rule, Clock.Now);
    }

    protected virtual CampaignRuleDto MapToDto(CrossCampaignRule rule, DateTime now)
    {
        string statusKey;
        if (!rule.IsActive)
        {
            statusKey = "Common:Inactive";
        }
        else if (now > rule.ValidUntil)
        {
            statusKey = "Common:Expired";
        }
        else if (now < rule.ValidFrom)
        {
            statusKey = "Common:NotStarted";
        }
        else
        {
            statusKey = "Common:Active";
        }

        return new CampaignRuleDto
        {
            Id = rule.Id,
            CreationTime = rule.CreationTime,
            CreatorId = rule.CreatorId,
            LastModificationTime = rule.LastModificationTime,
            LastModifierId = rule.LastModifierId,
            Name = rule.Name,
            MinimumFuelAmount = rule.MinimumFuelAmount.Amount,
            Currency = rule.MinimumFuelAmount.Currency,
            TargetDryCategory = rule.TargetDryCategory,
            DiscountPercentage = rule.DiscountPercentage,
            ValidFrom = rule.ValidFrom,
            ValidUntil = rule.ValidUntil,
            IsActive = rule.IsActive,
            IsCurrentlyUsable = rule.IsUsableAt(now),
            StatusKey = statusKey
        };
    }
}
