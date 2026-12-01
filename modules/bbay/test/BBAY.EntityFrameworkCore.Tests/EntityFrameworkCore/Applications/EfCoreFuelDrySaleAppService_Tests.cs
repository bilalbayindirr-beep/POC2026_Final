using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly;
using Volo.Abp.Domain.Repositories;
using Xunit;

namespace BBAY.EntityFrameworkCore.Applications;

public class EfCoreFuelDrySaleAppService_Tests : BBAYEntityFrameworkCoreTestBase
{
    private readonly ISaleAppService _saleAppService;
    private readonly IRepository<Sale, System.Guid> _saleRepository;

    public EfCoreFuelDrySaleAppService_Tests()
    {
        _saleAppService = GetRequiredService<ISaleAppService>();
        _saleRepository = GetRequiredService<IRepository<Sale, System.Guid>>();
    }

    [Fact]
    public async Task CreateAsync_Should_Persist_Sale_With_OwnsOne_Money_And_Update_Shift_Summary_Via_LocalEvent()
    {
        var created = await _saleAppService.CreateAsync(new CreateMixedSaleDto
        {
            FuelLines = new List<CreateFuelSaleLineDto>
            {
                new()
                {
                    FuelType = FuelType.Unleaded95,
                    PumpNumber = 2,
                    Liters = 30m,
                    UnitPrice = 40m
                }
            },
            DryLines = new List<CreateDrySaleLineDto>
            {
                new()
                {
                    ProductCode = "DRY-COF-01",
                    ProductName = "Filtre Kahve",
                    Category = DryCategory.Coffee,
                    Quantity = 2,
                    UnitPrice = 80m
                }
            }
        });

        created.Status.ShouldBe(SaleStatus.Completed);
        created.TotalFuelAmount.ShouldBe(1200m);
        created.TotalDryGrossAmount.ShouldBe(160m);
        created.TotalDiscountAmount.ShouldBe(80m);
        created.NetPayableAmount.ShouldBe(1280m);

        await WithUnitOfWorkAsync(async () =>
        {
            var persisted = await _saleRepository.GetAsync(created.Id, includeDetails: true);
            persisted.FuelLines.Count.ShouldBe(1);
            persisted.DryLines.Count.ShouldBe(1);
            persisted.NetPayableAmount.Amount.ShouldBe(1280m);
        });

        var shiftSummary = await _saleAppService.GetTodayShiftSummaryAsync();
        shiftSummary.CompletedSaleCount.ShouldBeGreaterThanOrEqualTo(1);
        shiftSummary.TotalFuelLiters.ShouldBeGreaterThanOrEqualTo(30m);
        shiftSummary.TotalDiscountAmount.ShouldBeGreaterThanOrEqualTo(80m);
        shiftSummary.TotalNetAmount.ShouldBeGreaterThanOrEqualTo(1280m);
    }
}
