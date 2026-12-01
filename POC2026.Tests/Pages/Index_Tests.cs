using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace POC2026.Web.Pages;

[Collection(POC2026TestConsts.CollectionDefinitionName)]
public class Index_Tests : POC2026TestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
