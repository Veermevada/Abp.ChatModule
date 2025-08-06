using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace Abp.ChatModule.EntityFrameworkCore;

[DependsOn(
    typeof(ChatModuleDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class ChatModuleEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<ChatModuleDbContext>(options =>
        {
            options.AddDefaultRepositories<IChatModuleDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
