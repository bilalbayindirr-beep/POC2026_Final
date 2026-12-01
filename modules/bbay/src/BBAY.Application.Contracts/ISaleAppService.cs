using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BBAY;

public interface ISaleAppService : IApplicationService
{
    Task<SalePreviewDto> CalculatePreviewAsync(CreateMixedSaleDto input);

    Task<SaleDto> CreateAsync(CreateMixedSaleDto input);

    Task<ListResultDto<SaleDto>> GetRecentListAsync(int maxResultCount = 10);

    Task<DailyShiftSummaryDto> GetTodayShiftSummaryAsync();
}
