using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasMany(r => r.Categories)
            .WithOne(c => c.Restaurant).HasForeignKey(c => c.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Items)
            .WithOne(i => i.Restaurant).HasForeignKey(i => i.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Orders)
            .WithOne(o => o.Restaurant).HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Branches)
            .WithOne(rb => rb.Restaurant).HasForeignKey(rb => rb.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Reviews)
            .WithOne(rv => rv.Restaurant).HasForeignKey(rv => rv.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Images)
            .WithOne(ri => ri.Restaurant).HasForeignKey(ri => ri.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Conversations)
            .WithOne(c => c.Restaurant).HasForeignKey(c => c.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Wallet)
            .WithOne(w => w.Restaurant).HasForeignKey<Wallet>(w => w.RestaurantId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
