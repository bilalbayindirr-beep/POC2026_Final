using Volo.Abp.Modularity;

namespace BBAY;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class BBAYDomainTestBase<TStartupModule> : BBAYTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
