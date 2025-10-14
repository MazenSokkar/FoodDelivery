using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Review : BaseEntity
    {
        public int OrderId { get; set; }

        public required Order Order { get; set; }

        public int UserId { get; set; }

        public required User User { get; set; }

        public int RestaurantId { get; set; }

        public required Restaurant Restaurant { get; set; }

        public string? ReviewText { get; set; }

        public double Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
