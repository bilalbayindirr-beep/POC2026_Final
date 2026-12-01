using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace POC2026.Data;

public class POC2026DbContextFactory : IDesignTimeDbContextFactory<POC2026DbContext>
{
    public POC2026DbContext CreateDbContext(string[] args)
    {
        POC2026GlobalFeatureConfigurator.Configure();
        POC2026ModuleExtensionConfigurator.Configure();

        POC2026EfCoreEntityExtensionMappings.Configure();
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<POC2026DbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));

        return new POC2026DbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}