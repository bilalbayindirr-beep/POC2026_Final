using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BBAY;

public interface ICampaignAppService : IApplicationService
{
    Task<ListResultDto<CampaignRuleDto>> GetListAsync();

    Task<CampaignRuleDto> CreateAsync(CreateCampaignRuleDto input);

    Task<CampaignRuleDto> ToggleActiveAsync(Guid id);
}
