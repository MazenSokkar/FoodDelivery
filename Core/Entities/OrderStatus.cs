using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class OrderStatus : BaseEntity
    {
        public required string Name { get; set; }

        // Navigation property
        public ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
