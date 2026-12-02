using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BBAY.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace BBAY;

[Authorize(BBAYPermissions.Sales.Default)]
public class SaleAppService : BBAYAppService, ISaleAppService
{
    private readonly IRepository<Sale, Guid> _saleRepository;
    private readonly IRepository<CrossCampaignRule, Guid> _campaignRepository;
    private readonly IRepository<DailyShiftSummary, Guid> _shiftSummaryRepository;
    private readonly CampaignManager _campaignManager;

    public SaleAppService(
        IRepository<Sale, Guid> saleRepository,
        IRepository<CrossCampaignRule, Guid> campaignRepository,
        IRepository<DailyShiftSummary, Guid> shiftSummaryRepository,
        CampaignManager campaignManager)
    {
        _saleRepository = saleRepository;
        _campaignRepository = campaignRepository;
        _shiftSummaryRepository = shiftSummaryRepository;
        _campaignManager = campaignManager;
    }

    public virtual async Task<SalePreviewDto> CalculatePreviewAsync(CreateMixedSaleDto input)
    {
        var sale = await BuildDraftSaleWithCampaignAsync("PREVIEW", input);

        return new SalePreviewDto
        {
            AppliedCampaignRuleId = sale.AppliedCampaignRuleId,
            AppliedCampaignName = sale.AppliedCampaignName,
            TotalFuelAmount = sale.TotalFuelAmount.Amount,
            TotalDryGrossAmount = sale.TotalDryGrossAmount.Amount,
            TotalDiscountAmount = sale.TotalDiscountAmount.Amount,
            NetPayableAmount = sale.NetPayableAmount.Amount,
            Currency = sale.NetPayableAmount.Currency,
            DryLines = sale.DryLines.Select(MapDryLine).ToList()
        };
    }

    [Authorize(BBAYPermissions.Sales.Create)]
    public virtual async Task<SaleDto> CreateAsync(CreateMixedSaleDto input)
    {
        var now = Clock.Now;
        var receiptNumber = $"BBAY-{now:yyyyMMddHHmmss}-{GuidGenerator.Create().ToString("N")[..4].ToUpperInvariant()}";

        var sale = await BuildDraftSaleWithCampaignAsync(receiptNumber, input);
        sale.Complete(now);

        await _saleRepository.InsertAsync(sale, autoSave: true);

        return MapSale(sale);
    }

    public virtual async Task<ListResultDto<SaleDto>> GetRecentListAsync(int maxResultCount = 10)
    {
        var limit = Math.Clamp(maxResultCount, 1, 50);
        var queryable = await _saleRepository.WithDetailsAsync();
        var sales = await AsyncExecuter.ToListAsync(
            queryable
                .OrderByDescending(x => x.CreationTime)
                .Take(limit));

        return new ListResultDto<SaleDto>(sales.Select(MapSale).ToList());
    }

    public virtual async Task<DailyShiftSummaryDto> GetTodayShiftSummaryAsync()
    {
        var today = Clock.Now.Date;
        var summary = await _shiftSummaryRepository.FindAsync(x => x.ShiftDate == today);

        if (summary == null)
        {
            return new DailyShiftSummaryDto
            {
                ShiftDate = today,
                CompletedSaleCount = 0,
                TotalFuelLiters = 0m,
                TotalFuelGrossAmount = 0m,
                TotalDryGrossAmount = 0m,
                TotalDiscountAmount = 0m,
                TotalNetAmount = 0m,
                Currency = BBAYConsts.DefaultCurrency
            };
        }

        return new DailyShiftSummaryDto
        {
            ShiftDate = summary.ShiftDate,
            CompletedSaleCount = summary.CompletedSaleCount,
            TotalFuelLiters = summary.TotalFuelLiters,
            TotalFuelGrossAmount = summary.TotalFuelGrossAmount.Amount,
            TotalDryGrossAmount = summary.TotalDryGrossAmount.Amount,
            TotalDiscountAmount = summary.TotalDiscountAmount.Amount,
            TotalNetAmount = summary.TotalNetAmount.Amount,
            Currency = summary.TotalNetAmount.Currency
        };
    }

    protected virtual async Task<Sale> BuildDraftSaleWithCampaignAsync(string receiptNumber, CreateMixedSaleDto input)
    {
        var sale = new Sale(GuidGenerator.Create(), receiptNumber, BBAYConsts.DefaultCurrency);

        if (input.FuelLines != null)
        {
            foreach (var fuelLine in input.FuelLines)
            {
                sale.AddFuelLine(
                    GuidGenerator.Create(),
                    fuelLine.FuelType,
                    fuelLine.PumpNumber,
                    fuelLine.Liters,
                    new Money(fuelLine.UnitPrice, BBAYConsts.DefaultCurrency));
            }
        }

        if (input.DryLines != null)
        {
            foreach (var dryLine in input.DryLines)
            {
                sale.AddDryLine(
                    GuidGenerator.Create(),
                    dryLine.ProductCode,
                    dryLine.ProductName,
                    dryLine.Category,
                    dryLine.Quantity,
                    new Money(dryLine.UnitPrice, BBAYConsts.DefaultCurrency));
            }
        }

        var now = Clock.Now;
        if (input.SelectedCampaignRuleId.HasValue)
        {
            var selectedRule = await _campaignRepository.GetAsync(input.SelectedCampaignRuleId.Value);
            _campaignManager.ApplyCampaign(sale, selectedRule, now);
        }
        else
        {
            var allRules = await _campaignRepository.GetListAsync();
            _campaignManager.FindBestMatchingActiveRule(sale, allRules, now);
        }

        return sale;
    }

    protected virtual SaleDto MapSale(Sale sale)
    {
        return new SaleDto
        {
            Id = sale.Id,
            CreationTime = sale.CreationTime,
            CreatorId = sale.CreatorId,
            LastModificationTime = sale.LastModificationTime,
            LastModifierId = sale.LastModifierId,
            ReceiptNumber = sale.ReceiptNumber,
            Status = sale.Status,
            AppliedCampaignRuleId = sale.AppliedCampaignRuleId,
            AppliedCampaignName = sale.AppliedCampaignName,
            TotalFuelAmount = sale.TotalFuelAmount.Amount,
            TotalDryGrossAmount = sale.TotalDryGrossAmount.Amount,
            TotalDiscountAmount = sale.TotalDiscountAmount.Amount,
            NetPayableAmount = sale.NetPayableAmount.Amount,
            Currency = sale.NetPayableAmount.Currency,
            FuelLines = sale.FuelLines.Select(MapFuelLine).ToList(),
            DryLines = sale.DryLines.Select(MapDryLine).ToList()
        };
    }

    protected virtual FuelSaleLineDto MapFuelLine(FuelSaleLine line)
    {
        return new FuelSaleLineDto
        {
            Id = line.Id,
            FuelType = line.FuelType,
            PumpNumber = line.PumpNumber,
            Liters = line.Liters,
            UnitPrice = line.UnitPrice.Amount,
            LineTotal = line.LineTotal.Amount,
            Currency = line.LineTotal.Currency
        };
    }

    protected virtual DrySaleLineDto MapDryLine(DrySaleLine line)
    {
        return new DrySaleLineDto
        {
            Id = line.Id,
            ProductCode = line.ProductCode,
            ProductName = line.ProductName,
            Category = line.Category,
            Quantity = line.Quantity,
            UnitPrice = line.UnitPrice.Amount,
            GrossAmount = line.GrossAmount.Amount,
            DiscountAmount = line.DiscountAmount.Amount,
            NetAmount = line.NetAmount.Amount,
            Currency = line.NetAmount.Currency
        };
    }
}
