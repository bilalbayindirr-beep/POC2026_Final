using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace BBAY;

public class FuelSaleLine : Entity<Guid>
{
    public Guid SaleId { get; private set; }
    public FuelType FuelType { get; private set; }
    public int PumpNumber { get; private set; }
    public decimal Liters { get; private set; }
    public Money UnitPrice { get; private set; } = null!;
    public Money LineTotal { get; private set; } = null!;

    protected FuelSaleLine()
    {
    }

    internal FuelSaleLine(
        Guid id,
        Guid saleId,
        FuelType fuelType,
        int pumpNumber,
        decimal liters,
        Money unitPrice) : base(id)
    {
        if (pumpNumber <= 0)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidPumpNumber)
                .WithData("PumpNumber", pumpNumber);
        }

        if (liters <= 0)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidFuelLiters)
                .WithData("Liters", liters);
        }

        Check.NotNull(unitPrice, nameof(unitPrice));

        SaleId = saleId;
        FuelType = fuelType;
        PumpNumber = pumpNumber;
        Liters = decimal.Round(liters, 3, MidpointRounding.AwayFromZero);
        UnitPrice = unitPrice.Copy();
        LineTotal = unitPrice.Multiply(Liters).Copy();
    }
}
