using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace BBAY;

public class CampaignManager : DomainService
{
    public virtual void ApplyCampaign(Sale sale, CrossCampaignRule rule, DateTime? evaluationTime = null)
    {
        Check.NotNull(sale, nameof(sale));
        Check.NotNull(rule, nameof(rule));

        var now = evaluationTime ?? Clock.Now;
        rule.EnsureUsableAt(now);

        if (!string.Equals(sale.TotalFuelAmount.Currency, rule.MinimumFuelAmount.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException(BBAYErrorCodes.CurrencyMismatch)
                .WithData("Left", sale.TotalFuelAmount.Currency)
                .WithData("Right", rule.MinimumFuelAmount.Currency);
        }

        if (sale.TotalFuelAmount.Amount < rule.MinimumFuelAmount.Amount)
        {
            sale.ApplyCampaignDiscounts(null, 0m);
            return;
        }

        sale.ApplyCampaignDiscounts(rule, rule.DiscountPercentage);
    }

    public virtual CrossCampaignRule? FindBestMatchingActiveRule(
        Sale sale,
        IEnumerable<CrossCampaignRule> rules,
        DateTime? evaluationTime = null)
    {
        Check.NotNull(sale, nameof(sale));
        Check.NotNull(rules, nameof(rules));

        var now = evaluationTime ?? Clock.Now;

        CrossCampaignRule? bestRule = null;
        decimal bestDiscount = 0m;

        foreach (var rule in rules)
        {
            if (!rule.IsUsableAt(now))
            {
                continue;
            }

            if (!string.Equals(sale.TotalFuelAmount.Currency, rule.MinimumFuelAmount.Currency, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (sale.TotalFuelAmount.Amount < rule.MinimumFuelAmount.Amount)
            {
                continue;
            }

            var potentialDiscount = sale.DryLines
                .Where(d => d.Category == rule.TargetDryCategory)
                .Sum(d => d.GrossAmount.ApplyPercentage(rule.DiscountPercentage).Amount);

            if (potentialDiscount > bestDiscount)
            {
                bestDiscount = potentialDiscount;
                bestRule = rule;
            }
        }

        if (bestRule != null && bestDiscount > 0m)
        {
            sale.ApplyCampaignDiscounts(bestRule, bestRule.DiscountPercentage);
            return bestRule;
        }

        sale.ApplyCampaignDiscounts(null, 0m);
        return null;
    }
}
