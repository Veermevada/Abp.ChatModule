using Abp.ChatModule.ChatRooms;
using Abp.ChatModule.Extensions;
using Abp.ChatModule.Messages;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Abp.ChatModule.EntityFrameworkCore;

[ConnectionStringName(ChatModuleDbProperties.ConnectionStringName)]
public class ChatModuleDbContext : AbpDbContext<ChatModuleDbContext>, IChatModuleDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public DbSet<ChatRoom> ChatRooms { get; set; }

    public DbSet<Message> Messages { get; set; }

    public ChatModuleDbContext(DbContextOptions<ChatModuleDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureChatModule();
        builder.ConfigureChatModuleEntities();
    }
}
