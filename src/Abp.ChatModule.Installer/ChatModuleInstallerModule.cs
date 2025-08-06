using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Abp.ChatModule;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class ChatModuleInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<ChatModuleInstallerModule>();
        });
    }
}
