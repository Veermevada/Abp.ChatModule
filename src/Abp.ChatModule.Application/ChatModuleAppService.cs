using Abp.ChatModule.Localization;
using Volo.Abp.Application.Services;

namespace Abp.ChatModule;

public abstract class ChatModuleAppService : ApplicationService
{
    protected ChatModuleAppService()
    {
        LocalizationResource = typeof(ChatModuleResource);
        ObjectMapperContext = typeof(ChatModuleApplicationModule);
    }
}
