using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Category : BaseEntity
    {
        public int RestaurantId { get; set; }

        public required Restaurant Restaurant { get; set; }

        public required string Name { get; set; }

        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
