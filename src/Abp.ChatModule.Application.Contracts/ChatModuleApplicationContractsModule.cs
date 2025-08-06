using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Abp.ChatModule;

[DependsOn(
    typeof(ChatModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class ChatModuleApplicationContractsModule : AbpModule
{

}
