using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Core.Entities
{
    public class Restaurant : BaseEntity
    {
        public required string Name { get; set; }

        public required string Description { get; set; }

        public required int DeliveryTime { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // Navigation properties
        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<RestaurantBranch> Branches { get; set; } = new List<RestaurantBranch>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Item> Items { get; set; } = new List<Item>();
        public ICollection<RestaurantImage> Images { get; set; } = new List<RestaurantImage>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public Wallet? Wallet { get; set; }
    }
}
