using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace BBAY;

public class CreateFuelSaleLineDto
{
    public FuelType FuelType { get; set; } = FuelType.Unleaded95;
    public int PumpNumber { get; set; } = 1;
    public decimal Liters { get; set; }
    public decimal UnitPrice { get; set; }
}

public class CreateDrySaleLineDto
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public DryCategory Category { get; set; } = DryCategory.Coffee;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
}

public class CreateMixedSaleDto
{
    public Guid? SelectedCampaignRuleId { get; set; }
    public List<CreateFuelSaleLineDto> FuelLines { get; set; } = new();
    public List<CreateDrySaleLineDto> DryLines { get; set; } = new();
}

public class FuelSaleLineDto : EntityDto<Guid>
{
    public FuelType FuelType { get; set; }
    public int PumpNumber { get; set; }
    public decimal Liters { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string Currency { get; set; } = BBAYConsts.DefaultCurrency;
}

public class DrySaleLineDto : EntityDto<Guid>
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public DryCategory Category { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal NetAmount { get; set; }
    public string Currency { get; set; } = BBAYConsts.DefaultCurrency;
}

public class SaleDto : AuditedEntityDto<Guid>
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public SaleStatus Status { get; set; }
    public Guid? AppliedCampaignRuleId { get; set; }
    public string? AppliedCampaignName { get; set; }
    public decimal TotalFuelAmount { get; set; }
    public decimal TotalDryGrossAmount { get; set; }
    public decimal TotalDiscountAmount { get; set; }
    public decimal NetPayableAmount { get; set; }
    public string Currency { get; set; } = BBAYConsts.DefaultCurrency;
    public List<FuelSaleLineDto> FuelLines { get; set; } = new();
    public List<DrySaleLineDto> DryLines { get; set; } = new();
}

public class SalePreviewDto
{
    public Guid? AppliedCampaignRuleId { get; set; }
    public string? AppliedCampaignName { get; set; }
    public decimal TotalFuelAmount { get; set; }
    public decimal TotalDryGrossAmount { get; set; }
    public decimal TotalDiscountAmount { get; set; }
    public decimal NetPayableAmount { get; set; }
    public string Currency { get; set; } = BBAYConsts.DefaultCurrency;
    public List<DrySaleLineDto> DryLines { get; set; } = new();
}

public class DailyShiftSummaryDto
{
    public DateTime ShiftDate { get; set; }
    public int CompletedSaleCount { get; set; }
    public decimal TotalFuelLiters { get; set; }
    public decimal TotalFuelGrossAmount { get; set; }
    public decimal TotalDryGrossAmount { get; set; }
    public decimal TotalDiscountAmount { get; set; }
    public decimal TotalNetAmount { get; set; }
    public string Currency { get; set; } = BBAYConsts.DefaultCurrency;
}
