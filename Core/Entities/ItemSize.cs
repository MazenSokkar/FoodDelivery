using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class ItemSize : BaseEntity
    {
        public int ItemId { get; set; }

        public required Item Item { get; set; }

        public int SizeId { get; set; }

        public required Size Size { get; set; }

        public decimal SizePrice { get; set; }
    }
}
