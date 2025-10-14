using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class FavouriteConfiguration : IEntityTypeConfiguration<Favourite>
{
    public void Configure(EntityTypeBuilder<Favourite> builder)
    {
        builder.HasIndex(f => new { f.UserId, f.ItemId }).IsUnique();
        builder.HasOne(f => f.User).WithMany(u => u.Favourites).HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(f => f.Item).WithMany(i => i.Favourites).HasForeignKey(f => f.ItemId).OnDelete(DeleteBehavior.Cascade);
    }
}
