using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class CartItem : BaseEntity
    {
        public int CartId { get; set; }

        public required Cart Cart { get; set; }

        public int ItemId { get; set; }

        public required Item Item { get; set; }

        public int? SizeId { get; set; }

        public Size? Size { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal ItemTotalPrice { get; set; }
    }
}
