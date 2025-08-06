using Volo.Abp.Modularity;

namespace Abp.ChatModule;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class ChatModuleApplicationTestBase<TStartupModule> : ChatModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
