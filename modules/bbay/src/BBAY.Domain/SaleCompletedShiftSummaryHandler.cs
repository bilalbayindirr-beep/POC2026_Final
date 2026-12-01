using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus;
using Volo.Abp.Guids;

namespace BBAY;

public class SaleCompletedShiftSummaryHandler : ILocalEventHandler<SaleCompletedEvent>, ITransientDependency
{
    private readonly IRepository<DailyShiftSummary, Guid> _summaryRepository;
    private readonly IGuidGenerator _guidGenerator;

    public SaleCompletedShiftSummaryHandler(
        IRepository<DailyShiftSummary, Guid> summaryRepository,
        IGuidGenerator guidGenerator)
    {
        _summaryRepository = summaryRepository;
        _guidGenerator = guidGenerator;
    }

    public virtual async Task HandleEventAsync(SaleCompletedEvent eventData)
    {
        var shiftDate = eventData.ShiftDate.Date;
        var summary = await _summaryRepository.FindAsync(x => x.ShiftDate == shiftDate);
        var isNew = summary == null;

        summary ??= new DailyShiftSummary(_guidGenerator.Create(), shiftDate, eventData.Currency);

        summary.RegisterSale(
            eventData.TotalFuelLiters,
            new Money(eventData.FuelGrossAmount, eventData.Currency),
            new Money(eventData.DryGrossAmount, eventData.Currency),
            new Money(eventData.DiscountAmount, eventData.Currency),
            new Money(eventData.NetAmount, eventData.Currency));

        if (isNew)
        {
            await _summaryRepository.InsertAsync(summary, autoSave: true);
        }
        else
        {
            await _summaryRepository.UpdateAsync(summary, autoSave: true);
        }
    }
}
