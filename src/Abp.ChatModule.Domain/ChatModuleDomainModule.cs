using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Abp.ChatModule;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(ChatModuleDomainSharedModule)
)]
public class ChatModuleDomainModule : AbpModule
{

}
