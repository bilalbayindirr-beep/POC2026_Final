using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace BBAY.EntityFrameworkCore;

public static class BBAYDbContextModelCreatingExtensions
{
    public static void ConfigureBBAY(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Sale>(b =>
        {
            b.ToTable(BBAYDbProperties.DbTablePrefix + "Sales", BBAYDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.ReceiptNumber)
                .IsRequired()
                .HasMaxLength(BBAYConsts.MaxReceiptNumberLength);

            b.Property(x => x.AppliedCampaignName)
                .HasMaxLength(BBAYConsts.MaxCampaignNameLength);

            b.HasIndex(x => x.ReceiptNumber).IsUnique();

            ConfigureMoney(b, x => x.TotalFuelAmount, "TotalFuelAmount", "TotalFuelCurrency");
            ConfigureMoney(b, x => x.TotalDryGrossAmount, "TotalDryGrossAmount", "TotalDryGrossCurrency");
            ConfigureMoney(b, x => x.TotalDiscountAmount, "TotalDiscountAmount", "TotalDiscountCurrency");
            ConfigureMoney(b, x => x.NetPayableAmount, "NetPayableAmount", "NetPayableCurrency");

            b.HasMany(x => x.FuelLines)
                .WithOne()
                .HasForeignKey(x => x.SaleId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            b.Navigation(x => x.FuelLines)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            b.HasMany(x => x.DryLines)
                .WithOne()
                .HasForeignKey(x => x.SaleId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            b.Navigation(x => x.DryLines)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        builder.Entity<FuelSaleLine>(b =>
        {
            b.ToTable(BBAYDbProperties.DbTablePrefix + "FuelSaleLines", BBAYDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Liters).HasPrecision(18, 3).IsRequired();

            ConfigureMoney(b, x => x.UnitPrice, "UnitPriceAmount", "UnitPriceCurrency");
            ConfigureMoney(b, x => x.LineTotal, "LineTotalAmount", "LineTotalCurrency");

            b.HasIndex(x => x.SaleId);
        });

        builder.Entity<DrySaleLine>(b =>
        {
            b.ToTable(BBAYDbProperties.DbTablePrefix + "DrySaleLines", BBAYDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.ProductCode)
                .IsRequired()
                .HasMaxLength(BBAYConsts.MaxProductCodeLength);

            b.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(BBAYConsts.MaxProductNameLength);

            ConfigureMoney(b, x => x.UnitPrice, "UnitPriceAmount", "UnitPriceCurrency");
            ConfigureMoney(b, x => x.GrossAmount, "GrossAmount", "GrossCurrency");
            ConfigureMoney(b, x => x.DiscountAmount, "DiscountAmount", "DiscountCurrency");
            ConfigureMoney(b, x => x.NetAmount, "NetAmount", "NetCurrency");

            b.HasIndex(x => x.SaleId);
        });

        builder.Entity<CrossCampaignRule>(b =>
        {
            b.ToTable(BBAYDbProperties.DbTablePrefix + "CrossCampaignRules", BBAYDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(BBAYConsts.MaxCampaignNameLength);

            b.Property(x => x.DiscountPercentage)
                .HasPrecision(5, 2)
                .IsRequired();

            ConfigureMoney(b, x => x.MinimumFuelAmount, "MinimumFuelAmount", "MinimumFuelCurrency");

            b.HasIndex(x => new { x.IsActive, x.ValidFrom, x.ValidUntil });
        });

        builder.Entity<DailyShiftSummary>(b =>
        {
            b.ToTable(BBAYDbProperties.DbTablePrefix + "DailyShiftSummaries", BBAYDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.TotalFuelLiters).HasPrecision(18, 3).IsRequired();
            b.HasIndex(x => x.ShiftDate).IsUnique();

            ConfigureMoney(b, x => x.TotalFuelGrossAmount, "TotalFuelGrossAmount", "TotalFuelGrossCurrency");
            ConfigureMoney(b, x => x.TotalDryGrossAmount, "TotalDryGrossAmount", "TotalDryGrossCurrency");
            ConfigureMoney(b, x => x.TotalDiscountAmount, "TotalDiscountAmount", "TotalDiscountCurrency");
            ConfigureMoney(b, x => x.TotalNetAmount, "TotalNetAmount", "TotalNetCurrency");
        });
    }

    private static void ConfigureMoney<TEntity>(
        EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Money?>> navigationExpression,
        string amountColumnName,
        string currencyColumnName)
        where TEntity : class
    {
        builder.OwnsOne(navigationExpression, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName(amountColumnName)
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName(currencyColumnName)
                .HasMaxLength(BBAYConsts.MaxCurrencyLength)
                .IsRequired();
        });

        builder.Navigation(navigationExpression).IsRequired();
    }
}
