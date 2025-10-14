using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class ItemImage : BaseEntity
    {
        public required string ImageUrl { get; set; }

        public int ItemId { get; set; }

        public required Item Item { get; set; }

        public int SortOrder { get; set; }
    }
}
