using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class PaymentProvider : BaseEntity
    {
        public required string Name { get; set; }

        public ICollection<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
    }
}
