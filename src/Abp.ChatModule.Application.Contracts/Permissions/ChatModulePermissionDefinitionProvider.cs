using Abp.ChatModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Abp.ChatModule.Permissions;

public class ChatModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ChatModulePermissions.GroupName, L("Permission:ChatModule"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ChatModuleResource>(name);
    }
}
