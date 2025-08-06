using Abp.ChatModule.ChatRooms;
using Abp.ChatModule.Messages;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace Abp.ChatModule.Extensions;

public static class ChatModuleDbContextModelBuildingExtensions
{
    public static void ConfigureChatModuleEntities(this ModelBuilder builder)
    {
        builder.Entity<ChatRoom>(b =>
        {
            b.ToTable($"{ChatModuleDbProperties.DbTablePrefix}_ChatRooms");
            b.HasKey(x => x.Id);
            b.ConfigureByConvention();
            b.Property(p => p.Type)
                .IsRequired();
            b.Property(p => p.IsDeleted)
                .HasDefaultValue(false);
        });
        builder.Entity<Message>(b =>
        {
            b.ToTable($"{ChatModuleDbProperties.DbTablePrefix}_Messages");
            b.HasKey(x => x.Id);
            b.ConfigureByConvention();
            b.Property(p => p.Content)
                .IsRequired();
            b.Property(p => p.IsRead)
                .HasDefaultValue(false);
            b.Property(p => p.IsDeleted)
                .HasDefaultValue(false);
            b.HasOne(o => o.ChatRoom)
                .WithMany()
                .HasForeignKey(f => f.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(o => o.ReplyToMessage)
                .WithMany()
                .HasForeignKey(f => f.ReplyToMessageId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
