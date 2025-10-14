using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    public enum MessageType
    {
        Text,
        Image,
        Video,
        File,
        System
    }

    public class Message : BaseEntity
    {
        public int ConversationId { get; set; }

        public required Conversation Conversation { get; set; }

        public int SenderId { get; set; }

        public required User Sender { get; set; }

        public MessageType MessageType { get; set; } = MessageType.Text;

        public required string MessageText { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAt { get; set; }
    }
}
