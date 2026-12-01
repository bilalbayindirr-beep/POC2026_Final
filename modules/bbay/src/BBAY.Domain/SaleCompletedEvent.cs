using System;

namespace BBAY;

public class SaleCompletedEvent
{
    public Guid SaleId { get; }
    public string ReceiptNumber { get; }
    public DateTime ShiftDate { get; }
    public decimal TotalFuelLiters { get; }
    public decimal FuelGrossAmount { get; }
    public decimal DryGrossAmount { get; }
    public decimal DiscountAmount { get; }
    public decimal NetAmount { get; }
    public string Currency { get; }

    public SaleCompletedEvent(
        Guid saleId,
        string receiptNumber,
        DateTime shiftDate,
        decimal totalFuelLiters,
        decimal fuelGrossAmount,
        decimal dryGrossAmount,
        decimal discountAmount,
        decimal netAmount,
        string currency)
    {
        SaleId = saleId;
        ReceiptNumber = receiptNumber;
        ShiftDate = shiftDate.Date;
        TotalFuelLiters = totalFuelLiters;
        FuelGrossAmount = fuelGrossAmount;
        DryGrossAmount = dryGrossAmount;
        DiscountAmount = discountAmount;
        NetAmount = netAmount;
        Currency = currency;
    }
}
