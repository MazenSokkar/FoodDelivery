using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class User : BaseEntity
    {
        public required string Name { get; set; }

        public required string Email { get; set; }

        public required string PhoneNumber { get; set; }

        public required string PasswordHash { get; set; }

        public required int RoleId { get; set; }

        public required Role Role { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Address> Addresses { get; set; } = new List<Address>();

        public ICollection<Cart> Carts { get; set; } = new List<Cart>();

        public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();

        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public Wallet? Wallet { get; set; }

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public ICollection<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
    }
}
