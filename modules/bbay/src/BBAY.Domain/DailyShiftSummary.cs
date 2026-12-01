using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace BBAY;

public class DailyShiftSummary : FullAuditedAggregateRoot<Guid>
{
    public DateTime ShiftDate { get; private set; }
    public int CompletedSaleCount { get; private set; }
    public decimal TotalFuelLiters { get; private set; }
    public Money TotalFuelGrossAmount { get; private set; } = null!;
    public Money TotalDryGrossAmount { get; private set; } = null!;
    public Money TotalDiscountAmount { get; private set; } = null!;
    public Money TotalNetAmount { get; private set; } = null!;

    protected DailyShiftSummary()
    {
    }

    public DailyShiftSummary(Guid id, DateTime shiftDate, string currency = BBAYConsts.DefaultCurrency) : base(id)
    {
        ShiftDate = shiftDate.Date;
        CompletedSaleCount = 0;
        TotalFuelLiters = 0m;
        TotalFuelGrossAmount = Money.Zero(currency);
        TotalDryGrossAmount = Money.Zero(currency);
        TotalDiscountAmount = Money.Zero(currency);
        TotalNetAmount = Money.Zero(currency);
    }

    public void RegisterSale(
        decimal fuelLiters,
        Money fuelGross,
        Money dryGross,
        Money discount,
        Money net)
    {
        if (fuelLiters < 0)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidFuelLiters)
                .WithData("Liters", fuelLiters);
        }

        Check.NotNull(fuelGross, nameof(fuelGross));
        Check.NotNull(dryGross, nameof(dryGross));
        Check.NotNull(discount, nameof(discount));
        Check.NotNull(net, nameof(net));

        CompletedSaleCount += 1;
        TotalFuelLiters = decimal.Round(TotalFuelLiters + fuelLiters, 3, MidpointRounding.AwayFromZero);
        TotalFuelGrossAmount = TotalFuelGrossAmount.Add(fuelGross).Copy();
        TotalDryGrossAmount = TotalDryGrossAmount.Add(dryGross).Copy();
        TotalDiscountAmount = TotalDiscountAmount.Add(discount).Copy();
        TotalNetAmount = TotalNetAmount.Add(net).Copy();
    }
}
