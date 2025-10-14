using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Role : BaseEntity
    {
        public required string Name { get; set; }

        // Navigation properties
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
