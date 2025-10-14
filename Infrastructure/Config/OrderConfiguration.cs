using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasOne(x => x.User).WithMany(u => u.Orders).HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Restaurant).WithMany(r => r.Orders).HasForeignKey(i => i.RestaurantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Branch).WithMany().HasForeignKey(i => i.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DeliveryAddress).WithMany().HasForeignKey(i => i.DeliveryAddressId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PaymentMethod).WithMany(p => p.Orders).HasForeignKey(i => i.PaymentMethodId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.OrderStatus).WithMany(s => s.Orders).HasForeignKey(i => i.OrderStatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Review).WithOne(r => r.Order).HasForeignKey<Order>(o => o.ReviewId).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(x => x.OrderItems).WithOne(oi => oi.Order).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.StatusHistory).WithOne(sh => sh.Order).HasForeignKey(sh => sh.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Conversations).WithOne(c => c.Order).HasForeignKey(c => c.OrderId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.Subtotal).HasColumnType("decimal(18,2)");
        builder.Property(i => i.DeliveryFees).HasColumnType("decimal(18,2)");
        builder.Property(i => i.TaxFees).HasColumnType("decimal(18,2)");
        builder.Property(i => i.Discount).HasColumnType("decimal(18,2)");
        builder.Property(i => i.Total).HasColumnType("decimal(18,2)");
    }
}
