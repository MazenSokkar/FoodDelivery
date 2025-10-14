using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Config
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.Property(i => i.BasePrice).HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.Restaurant)
                .WithMany(r => r.Items)
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Category)
                .WithMany(c => c.Items)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(i => i.Ingredients)
                .WithOne(ing => ing.Item)
                .HasForeignKey(ing => ing.Id)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.ItemSizes)
                .WithOne(isz => isz.Item)
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.ItemImages)
                .WithOne(ii => ii.Item)
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
