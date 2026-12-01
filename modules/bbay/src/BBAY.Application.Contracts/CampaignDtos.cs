using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace BBAY;

public class CampaignRuleDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;
    public decimal MinimumFuelAmount { get; set; }
    public string Currency { get; set; } = BBAYConsts.DefaultCurrency;
    public DryCategory TargetDryCategory { get; set; }
    public decimal DiscountPercentage { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public bool IsActive { get; set; }
    public bool IsCurrentlyUsable { get; set; }
    public string StatusKey { get; set; } = string.Empty;
}

public class CreateCampaignRuleDto
{
    [Required]
    [StringLength(BBAYConsts.MaxCampaignNameLength)]
    public string Name { get; set; } = string.Empty;

    public decimal MinimumFuelAmount { get; set; }

    public DryCategory TargetDryCategory { get; set; } = DryCategory.Coffee;

    public decimal DiscountPercentage { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidUntil { get; set; }

    public bool IsActive { get; set; } = true;
}
