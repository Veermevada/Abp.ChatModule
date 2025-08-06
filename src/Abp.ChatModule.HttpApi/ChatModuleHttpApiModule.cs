using Localization.Resources.AbpUi;
using Abp.ChatModule.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace Abp.ChatModule;

[DependsOn(
    typeof(ChatModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class ChatModuleHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(ChatModuleHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<ChatModuleResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
