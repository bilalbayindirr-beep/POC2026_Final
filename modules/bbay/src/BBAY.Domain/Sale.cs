using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace BBAY;

public class Sale : FullAuditedAggregateRoot<Guid>
{
    private readonly List<FuelSaleLine> _fuelLines = new();
    private readonly List<DrySaleLine> _dryLines = new();

    public string ReceiptNumber { get; private set; } = null!;
    public SaleStatus Status { get; private set; }
    public Guid? AppliedCampaignRuleId { get; private set; }
    public string? AppliedCampaignName { get; private set; }
    public Money TotalFuelAmount { get; private set; } = null!;
    public Money TotalDryGrossAmount { get; private set; } = null!;
    public Money TotalDiscountAmount { get; private set; } = null!;
    public Money NetPayableAmount { get; private set; } = null!;

    public IReadOnlyCollection<FuelSaleLine> FuelLines => _fuelLines.AsReadOnly();
    public IReadOnlyCollection<DrySaleLine> DryLines => _dryLines.AsReadOnly();

    protected Sale()
    {
    }

    public Sale(Guid id, string receiptNumber, string currency = BBAYConsts.DefaultCurrency) : base(id)
    {
        ReceiptNumber = Check.NotNullOrWhiteSpace(receiptNumber, nameof(receiptNumber), BBAYConsts.MaxReceiptNumberLength);
        Status = SaleStatus.Draft;
        TotalFuelAmount = Money.Zero(currency);
        TotalDryGrossAmount = Money.Zero(currency);
        TotalDiscountAmount = Money.Zero(currency);
        NetPayableAmount = Money.Zero(currency);
    }

    public FuelSaleLine AddFuelLine(
        Guid lineId,
        FuelType fuelType,
        int pumpNumber,
        decimal liters,
        Money unitPrice)
    {
        EnsureDraft();
        Check.NotNull(unitPrice, nameof(unitPrice));
        EnsureMatchingCurrency(unitPrice);

        var line = new FuelSaleLine(lineId, Id, fuelType, pumpNumber, liters, unitPrice);
        _fuelLines.Add(line);
        RecalculateTotals();
        return line;
    }

    public DrySaleLine AddDryLine(
        Guid lineId,
        string productCode,
        string productName,
        DryCategory category,
        int quantity,
        Money unitPrice)
    {
        EnsureDraft();
        Check.NotNull(unitPrice, nameof(unitPrice));
        EnsureMatchingCurrency(unitPrice);

        var line = new DrySaleLine(lineId, Id, productCode, productName, category, quantity, unitPrice);
        _dryLines.Add(line);
        RecalculateTotals();
        return line;
    }

    internal void ApplyCampaignDiscounts(CrossCampaignRule? rule, decimal discountPercentage)
    {
        EnsureDraft();

        foreach (var dryLine in _dryLines)
        {
            dryLine.ClearDiscount();
        }

        if (rule == null || discountPercentage <= 0)
        {
            AppliedCampaignRuleId = null;
            AppliedCampaignName = null;
        }
        else
        {
            AppliedCampaignRuleId = rule.Id;
            AppliedCampaignName = rule.Name;

            foreach (var dryLine in _dryLines.Where(x => x.Category == rule.TargetDryCategory))
            {
                var discount = dryLine.GrossAmount.ApplyPercentage(discountPercentage);
                dryLine.ApplyDiscount(discount);
            }
        }

        RecalculateTotals();
    }

    public void RecalculateTotals()
    {
        var currency = TotalFuelAmount.Currency;

        var fuelTotal = Money.Zero(currency);
        foreach (var line in _fuelLines)
        {
            fuelTotal = fuelTotal.Add(line.LineTotal);
        }

        var dryGross = Money.Zero(currency);
        var dryDiscount = Money.Zero(currency);
        foreach (var line in _dryLines)
        {
            dryGross = dryGross.Add(line.GrossAmount);
            dryDiscount = dryDiscount.Add(line.DiscountAmount);
        }

        TotalFuelAmount = fuelTotal.Copy();
        TotalDryGrossAmount = dryGross.Copy();
        TotalDiscountAmount = dryDiscount.Copy();
        NetPayableAmount = fuelTotal.Add(dryGross).Subtract(dryDiscount).Copy();
    }

    public void Complete(DateTime completedAt)
    {
        if (Status == SaleStatus.Completed)
        {
            throw new BusinessException(BBAYErrorCodes.SaleAlreadyCompleted);
        }

        if (_fuelLines.Count == 0 && _dryLines.Count == 0)
        {
            throw new BusinessException(BBAYErrorCodes.EmptySaleCannotBeCompleted);
        }

        RecalculateTotals();
        Status = SaleStatus.Completed;

        var totalFuelLiters = _fuelLines.Sum(x => x.Liters);

        AddLocalEvent(new SaleCompletedEvent(
            Id,
            ReceiptNumber,
            completedAt.Date,
            totalFuelLiters,
            TotalFuelAmount.Amount,
            TotalDryGrossAmount.Amount,
            TotalDiscountAmount.Amount,
            NetPayableAmount.Amount,
            NetPayableAmount.Currency));
    }

    private void EnsureDraft()
    {
        if (Status != SaleStatus.Draft)
        {
            throw new BusinessException(BBAYErrorCodes.SaleAlreadyCompleted);
        }
    }

    private void EnsureMatchingCurrency(Money money)
    {
        if (!string.Equals(TotalFuelAmount.Currency, money.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException(BBAYErrorCodes.CurrencyMismatch)
                .WithData("Left", TotalFuelAmount.Currency)
                .WithData("Right", money.Currency);
        }
    }
}
