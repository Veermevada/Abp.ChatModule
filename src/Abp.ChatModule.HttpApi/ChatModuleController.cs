using Abp.ChatModule.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Abp.ChatModule;

public abstract class ChatModuleController : AbpControllerBase
{
    protected ChatModuleController()
    {
        LocalizationResource = typeof(ChatModuleResource);
    }
}
