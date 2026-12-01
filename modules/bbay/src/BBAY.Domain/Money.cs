using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace BBAY;

public class Money : ValueObject
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = BBAYConsts.DefaultCurrency;

    private Money()
    {
    }

    public Money(decimal amount, string currency = BBAYConsts.DefaultCurrency)
    {
        if (amount < 0)
        {
            throw new BusinessException(BBAYErrorCodes.NegativeMoneyAmount)
                .WithData("Amount", amount);
        }

        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = Check.NotNullOrWhiteSpace(currency, nameof(currency), BBAYConsts.MaxCurrencyLength)
            .Trim()
            .ToUpperInvariant();
    }

    public static Money Zero(string currency = BBAYConsts.DefaultCurrency) => new(0m, currency);

    public Money Copy() => new(Amount, Currency);

    public Money Add(Money other)
    {
        Check.NotNull(other, nameof(other));
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        Check.NotNull(other, nameof(other));
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public Money Multiply(decimal factor)
    {
        if (factor < 0)
        {
            throw new BusinessException(BBAYErrorCodes.NegativeMoneyAmount)
                .WithData("Amount", factor);
        }

        return new Money(Amount * factor, Currency);
    }

    public Money ApplyPercentage(decimal percentage)
    {
        if (percentage < 0 || percentage > 100)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidDiscountPercentage)
                .WithData("DiscountPercentage", percentage);
        }

        return new Money(Amount * (percentage / 100m), Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException(BBAYErrorCodes.CurrencyMismatch)
                .WithData("Left", Currency)
                .WithData("Right", other.Currency);
        }
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:0.00} {Currency}";
}
