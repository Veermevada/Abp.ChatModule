using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Abp.ChatModule;

[DependsOn(
    typeof(ChatModuleApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class ChatModuleHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(ChatModuleApplicationContractsModule).Assembly,
            ChatModuleRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<ChatModuleHttpApiClientModule>();
        });

    }
}
