using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class OrderStatusHistory : BaseEntity
    {
        public int OrderId { get; set; }

        public required Order Order { get; set; }

        public int StatusId { get; set; }

        public required OrderStatus Status { get; set; }

        public int ChangedBy { get; set; }

        public DateTime ChangedOnUtc { get; set; } = DateTime.UtcNow;

        public string? Note { get; set; }
    }
}
