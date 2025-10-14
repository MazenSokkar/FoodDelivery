using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }

        public required Order Order { get; set; }

        public int ItemId { get; set; }

        public required Item Item { get; set; }

        public int? SizeId { get; set; }

        public Size? Size { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

    }
}
