using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Timing;

namespace BBAY;

public class BBAYCampaignDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;

    public BBAYCampaignDataSeedContributor(
        IServiceProvider serviceProvider,
        IGuidGenerator guidGenerator,
        IClock clock)
    {
        _serviceProvider = serviceProvider;
        _guidGenerator = guidGenerator;
        _clock = clock;
    }

    public virtual async Task SeedAsync(DataSeedContext context)
    {
        var ruleRepository = _serviceProvider.GetService<IRepository<CrossCampaignRule, Guid>>();
        if (ruleRepository == null)
        {
            return;
        }

        if (await ruleRepository.GetCountAsync() > 0)
        {
            return;
        }

        var now = _clock.Now;

        var rules = new[]
        {
            new CrossCampaignRule(
                _guidGenerator.Create(),
                "1.000 TL Yakıta Kahvede %50 İndirim",
                new Money(1000m, BBAYConsts.DefaultCurrency),
                DryCategory.Coffee,
                50m,
                now.AddDays(-15),
                now.AddDays(60),
                isActive: true),
            new CrossCampaignRule(
                _guidGenerator.Create(),
                "1.500 TL Yakıta Oto Bakım (Cam Suyu) %40 İndirim",
                new Money(1500m, BBAYConsts.DefaultCurrency),
                DryCategory.CarCare,
                40m,
                now.AddDays(-10),
                now.AddDays(45),
                isActive: true),
            new CrossCampaignRule(
                _guidGenerator.Create(),
                "Geçen Ayın Süresi Dolmuş Kahve Kampanyası (%50)",
                new Money(500m, BBAYConsts.DefaultCurrency),
                DryCategory.Coffee,
                50m,
                now.AddDays(-60),
                now.AddDays(-5),
                isActive: true)
        };

        await ruleRepository.InsertManyAsync(rules, autoSave: true);
    }
}
