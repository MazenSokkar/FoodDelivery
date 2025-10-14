using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public enum NotificationType
    {
        OrderUpdate,
        Promotion,
        SystemAlert,
        Message
    }


    public class Notification : BaseEntity
    {
        public int UserId { get; set; }

        public required User User { get; set; }

        public required NotificationType NotificationType { get; set; }

        public required string Title { get; set; }

        public required string Body { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
