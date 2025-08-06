namespace Abp.ChatModule;

public static class ChatModuleDbProperties
{
    public static string DbTablePrefix { get; set; } = "ChatModule";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "ChatModule";
}
