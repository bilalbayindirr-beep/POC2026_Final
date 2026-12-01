using Microsoft.AspNetCore.Builder;
using POC2026;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("POC2026.csproj");
await builder.RunAbpModuleAsync<POC2026TestModule>(applicationName: "POC2026");
namespace POC2026
{
    public partial class Program
    {
    }
}
