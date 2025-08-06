using Volo.Abp.Modularity;

namespace Abp.ChatModule;

[DependsOn(
    typeof(ChatModuleDomainModule),
    typeof(ChatModuleTestBaseModule)
)]
public class ChatModuleDomainTestModule : AbpModule
{

}
