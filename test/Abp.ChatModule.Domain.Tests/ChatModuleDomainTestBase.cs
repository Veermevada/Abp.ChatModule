using Volo.Abp.Modularity;

namespace Abp.ChatModule;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class ChatModuleDomainTestBase<TStartupModule> : ChatModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
