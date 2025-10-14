using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    public enum ConversationStatus
    {
        Open,
        Closed,
        Archived
    }

    public class Conversation : BaseEntity
    {
        public int UserId { get; set; }

        public required User User { get; set; }

        public int? RestaurantId { get; set; }

        public Restaurant? Restaurant { get; set; }

        public int? SupportId { get; set; }

        public User? Support { get; set; }

        public int? OrderId { get; set; }

        public Order? Order { get; set; }

        public required ConversationStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
