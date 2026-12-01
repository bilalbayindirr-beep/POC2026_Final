using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace BBAY;

public class CrossCampaignRule : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; } = null!;
    public Money MinimumFuelAmount { get; private set; } = null!;
    public DryCategory TargetDryCategory { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public DateTime ValidFrom { get; private set; }
    public DateTime ValidUntil { get; private set; }
    public bool IsActive { get; private set; }

    protected CrossCampaignRule()
    {
    }

    public CrossCampaignRule(
        Guid id,
        string name,
        Money minimumFuelAmount,
        DryCategory targetDryCategory,
        decimal discountPercentage,
        DateTime validFrom,
        DateTime validUntil,
        bool isActive = true) : base(id)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), BBAYConsts.MaxCampaignNameLength);
        Check.NotNull(minimumFuelAmount, nameof(minimumFuelAmount));

        if (discountPercentage <= 0 || discountPercentage > 100)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidDiscountPercentage)
                .WithData("DiscountPercentage", discountPercentage);
        }

        if (validUntil <= validFrom)
        {
            throw new BusinessException(BBAYErrorCodes.InvalidCampaignDateRange);
        }

        MinimumFuelAmount = minimumFuelAmount.Copy();
        TargetDryCategory = targetDryCategory;
        DiscountPercentage = decimal.Round(discountPercentage, 2, MidpointRounding.AwayFromZero);
        ValidFrom = validFrom;
        ValidUntil = validUntil;
        IsActive = isActive;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    public bool IsUsableAt(DateTime now)
    {
        return IsActive && now >= ValidFrom && now <= ValidUntil;
    }

    public void EnsureUsableAt(DateTime now)
    {
        if (!IsActive)
        {
            throw new BusinessException(BBAYErrorCodes.CampaignInactive)
                .WithData("CampaignName", Name);
        }

        if (now > ValidUntil)
        {
            throw new BusinessException(BBAYErrorCodes.CampaignExpired)
                .WithData("CampaignName", Name)
                .WithData("ValidUntil", ValidUntil.ToString("yyyy-MM-dd"));
        }

        if (now < ValidFrom)
        {
            throw new BusinessException(BBAYErrorCodes.CampaignNotYetStarted)
                .WithData("CampaignName", Name)
                .WithData("ValidFrom", ValidFrom.ToString("yyyy-MM-dd"));
        }
    }
}
