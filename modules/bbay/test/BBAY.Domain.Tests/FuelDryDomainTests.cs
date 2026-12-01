using System;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace BBAY;

public class FuelDryDomainTests : BBAYDomainTestBase<BBAYDomainTestModule>
{
    [Fact]
    public void Money_Should_Round_And_Reject_Negative_Or_CurrencyMismatch()
    {
        var rounded = new Money(12.345m, "try");
        rounded.Amount.ShouldBe(12.35m);
        rounded.Currency.ShouldBe("TRY");

        var negativeEx = Should.Throw<BusinessException>(() => new Money(-1m));
        negativeEx.Code.ShouldBe(BBAYErrorCodes.NegativeMoneyAmount);

        var mismatchEx = Should.Throw<BusinessException>(() => new Money(10m, "TRY").Add(new Money(5m, "USD")));
        mismatchEx.Code.ShouldBe(BBAYErrorCodes.CurrencyMismatch);
    }

    [Fact]
    public void Sale_Should_Enforce_Invariants_For_Empty_Receipt_And_Zero_Liters()
    {
        var emptySale = new Sale(Guid.NewGuid(), "R-001");
        var emptyEx = Should.Throw<BusinessException>(() => emptySale.Complete(DateTime.UtcNow));
        emptyEx.Code.ShouldBe(BBAYErrorCodes.EmptySaleCannotBeCompleted);

        var zeroLitersEx = Should.Throw<BusinessException>(() =>
            emptySale.AddFuelLine(Guid.NewGuid(), FuelType.Unleaded95, 1, 0m, new Money(40m)));
        zeroLitersEx.Code.ShouldBe(BBAYErrorCodes.InvalidFuelLiters);
    }
}
