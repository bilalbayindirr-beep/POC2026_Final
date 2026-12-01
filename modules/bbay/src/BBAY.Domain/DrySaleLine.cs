using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace BBAY;

public class DrySaleLine : Entity<Guid>
{
    public Guid SaleId { get; private set; }
    public string ProductCode { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public DryCategory Category { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = null!;
    public Money GrossAmount { get; private set; } = null!;
    public Money DiscountAmount { get; private set; } = null!;
    public Money NetAmount { get; private set; } = null!;

    protected DrySaleLine()
    {
    }

    internal DrySaleLine(
        Guid id,
        Guid saleId,
        string productCode,
        string productName,
        DryCategory category,
        int quantity,
        Money unitPrice) : base(id)
    {
        if (quantity <= 0)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidDryQuantity)
                .WithData("Quantity", quantity);
        }

        Check.NotNull(unitPrice, nameof(unitPrice));

        SaleId = saleId;
        ProductCode = Check.NotNullOrWhiteSpace(productCode, nameof(productCode), BBAYConsts.MaxProductCodeLength);
        ProductName = Check.NotNullOrWhiteSpace(productName, nameof(productName), BBAYConsts.MaxProductNameLength);
        Category = category;
        Quantity = quantity;
        UnitPrice = unitPrice.Copy();
        GrossAmount = unitPrice.Multiply(quantity).Copy();
        DiscountAmount = Money.Zero(unitPrice.Currency);
        NetAmount = GrossAmount.Copy();
    }

    internal void ApplyDiscount(Money discount)
    {
        Check.NotNull(discount, nameof(discount));

        var effectiveDiscount = discount.Amount > GrossAmount.Amount
            ? GrossAmount.Copy()
            : discount.Copy();

        DiscountAmount = effectiveDiscount;
        NetAmount = GrossAmount.Subtract(effectiveDiscount).Copy();
    }

    internal void ClearDiscount()
    {
        DiscountAmount = Money.Zero(GrossAmount.Currency);
        NetAmount = GrossAmount.Copy();
    }
}
