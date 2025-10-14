using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    public enum ItemType
    {
        PickUp,
        Delivery
    }

    public class Item : BaseEntity
    {
        public int RestaurantId { get; set; }

        public required Restaurant Restaurant { get; set; }

        public int CategoryId { get; set; }

        public required Category Category { get; set; }

        public required string Name { get; set; }

        public required string Description { get; set; }

        public required ItemType Type { get; set; }

        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public ICollection<ItemSize> ItemSizes { get; set; } = new List<ItemSize>();
        public ICollection<ItemImage> ItemImages { get; set; } = new List<ItemImage>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();
    }
}
