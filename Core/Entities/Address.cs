using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Address : BaseEntity
    {
        public int UserId { get; set; }

        public required User User { get; set; }

        public int TypeId { get; set; }

        public required AddressType Type { get; set; }

        public required string Line1 { get; set; }

        public string? Line2 { get; set; }

        public required string City { get; set; }

        public required string State { get; set; }

        public required string Country { get; set; }

        public string? PostalCode { get; set; }

        public bool IsPrimary { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        // Navigation property
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
