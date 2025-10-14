using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }

        public required User User { get; set; }

        public int RestaurantId { get; set; }

        public required Restaurant Restaurant { get; set; }

        public int BranchId { get; set; }

        public required RestaurantBranch Branch { get; set; }

        public int DeliveryAddressId { get; set; }

        public required Address DeliveryAddress { get; set; }

        public int PaymentMethodId { get; set; }

        public required PaymentMethod PaymentMethod { get; set; }

        public int? ReviewId { get; set; }

        public Review? Review { get; set; }

        public decimal Subtotal { get; set; }

        public decimal DeliveryFees { get; set; }

        public decimal TaxFees { get; set; }

        public decimal Discount { get; set; }

        public decimal Total { get; set; }

        public int OrderStatusId { get; set; }

        public required OrderStatus OrderStatus { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();

        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    }
}
