using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class PaymentMethod : BaseEntity
    {
        public int UserId { get; set; }

        public required User User { get; set; }

        public int ProviderId { get; set; }

        public required PaymentProvider Provider { get; set; }

        public required string ProviderToken { get; set; }

        public required string Last4 { get; set; }

        public int ExpMonth { get; set; }

        public int ExpYear { get; set; }

        public bool IsPrimary { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
