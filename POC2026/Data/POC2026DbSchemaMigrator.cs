using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace POC2026.Data;

public class POC2026DbSchemaMigrator : ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public POC2026DbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        
        /* We intentionally resolving the POC2026DbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<POC2026DbContext>()
            .Database
            .MigrateAsync();

    }
}
