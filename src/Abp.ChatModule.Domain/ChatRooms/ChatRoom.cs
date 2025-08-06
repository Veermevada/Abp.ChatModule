using Abp.ChatModule.Enums;
using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Abp.ChatModule.ChatRooms;

public class ChatRoom : AuditedAggregateRoot<Guid>, ISoftDelete
{
    public ChatRoom() { }

    public ChatRoom(Guid id, ChatRoomType type) : base(id)
    {
        Id = id;
        Type = type;
    }

    public ChatRoomType Type { get; private set; }

    public bool IsDeleted { get; private set; }

    protected bool IsChatRoomDeleted(bool isDeleted)
    {
        IsDeleted = isDeleted;
        return IsDeleted;
    }
}
