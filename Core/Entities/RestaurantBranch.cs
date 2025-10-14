using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class RestaurantBranch : BaseEntity
    {
        public int RestaurantId { get; set; }

        public required Restaurant Restaurant { get; set; }

        public int AddressId { get; set; }

        public required Address Address { get; set; }

        public TimeOnly OpensAt { get; set; }

        public TimeOnly ClosesAt { get; set; }

        public bool IsActive { get; set; }
    }
}
