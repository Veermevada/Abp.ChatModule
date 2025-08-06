using Volo.Abp.Reflection;

namespace Abp.ChatModule.Permissions;

public class ChatModulePermissions
{
    public const string GroupName = "ChatModule";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(ChatModulePermissions));
    }
}
