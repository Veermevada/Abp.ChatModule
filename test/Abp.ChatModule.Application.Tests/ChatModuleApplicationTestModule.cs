using Volo.Abp.Modularity;

namespace Abp.ChatModule;

[DependsOn(
    typeof(ChatModuleApplicationModule),
    typeof(ChatModuleDomainTestModule)
    )]
public class ChatModuleApplicationTestModule : AbpModule
{

}
