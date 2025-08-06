using Abp.ChatModule.ChatRooms;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Abp.ChatModule.Messages;

public class Message : AuditedAggregateRoot<Guid>, ISoftDelete
{
    public Guid ChatRoomId { get; set; }

    [ForeignKey(nameof(ChatRoomId))]
    public ChatRoom ChatRoom { get; set; } = new();

    public Guid SenderId { get; set; }

    public Guid ReceiverId { get; set; }

    public string Content { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime? ReadTime { get; set; }

    public Guid? ReplyToMessageId { get; set; }

    [ForeignKey(nameof(ReplyToMessageId))]
    public Message? ReplyToMessage { get; set; }

    public bool IsDeleted { get; set; }
}
