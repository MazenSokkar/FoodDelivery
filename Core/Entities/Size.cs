using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Size : BaseEntity
    {
        public required string Name { get; set; }

        // Navigation properties
        public ICollection<ItemSize> ItemSizes { get; set; } = new List<ItemSize>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
