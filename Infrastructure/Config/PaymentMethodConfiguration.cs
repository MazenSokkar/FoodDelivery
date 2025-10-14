using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.HasOne(x => x.User).WithMany(u => u.PaymentMethods).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Provider).WithMany(p => p.PaymentMethods).HasForeignKey(x => x.ProviderId).OnDelete(DeleteBehavior.Restrict);
    }
}
