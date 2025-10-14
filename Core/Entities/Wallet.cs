using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Wallet : BaseEntity
    {
        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? RestaurantId { get; set; }

        public Restaurant? Restaurant { get; set; }

        public decimal Balance { get; set; }

        public required string Currency { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
    }
}
