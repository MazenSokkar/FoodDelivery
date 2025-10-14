using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }

        public required User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
