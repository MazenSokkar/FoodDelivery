using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Config;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CartItem> builder)
    {
        builder.Property(ci => ci.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Property(ci => ci.ItemTotalPrice).HasColumnType("decimal(18,2)");

        builder.HasOne(ci => ci.Size)
               .WithMany(s => s.CartItems)
               .HasForeignKey(ci => ci.SizeId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(ci => ci.Item)
               .WithMany(i => i.CartItems)
               .HasForeignKey(ci => ci.ItemId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
