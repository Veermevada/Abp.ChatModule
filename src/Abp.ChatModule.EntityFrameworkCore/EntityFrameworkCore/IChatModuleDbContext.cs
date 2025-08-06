using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Abp.ChatModule.EntityFrameworkCore;

[ConnectionStringName(ChatModuleDbProperties.ConnectionStringName)]
public interface IChatModuleDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
