using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class AddressType : BaseEntity
    {
        public required string Name { get; set; }

        // Navigation properties
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
