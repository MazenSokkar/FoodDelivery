using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Favourite : BaseEntity
    {
        public int UserId { get; set; }
        public required User User { get; set; }
        public int ItemId { get; set; }
        public required Item Item { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
