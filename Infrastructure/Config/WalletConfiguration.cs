using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasOne(w => w.User)
            .WithOne(u => u.Wallet)
            .HasForeignKey<Wallet>(w => w.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(w => w.Currency).HasMaxLength(3).IsRequired();

        builder.HasOne(w => w.Restaurant)
            .WithOne(r => r.Wallet)
            .HasForeignKey<Wallet>(w => w.RestaurantId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(w => w.Transactions)
            .WithOne(t => t.Wallet)
            .HasForeignKey(t => t.WalletId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(w => w.Balance).HasColumnType("decimal(18,2)");
    }
}
