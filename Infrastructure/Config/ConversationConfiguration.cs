using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
       public void Configure(EntityTypeBuilder<Conversation> builder)
       {
              builder.HasOne(x => x.User)
                     .WithMany(u => u.Conversations)
                     .HasForeignKey(x => x.UserId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasMany(x => x.Messages)
                     .WithOne(m => m.Conversation)
                     .HasForeignKey(m => m.ConversationId)
                     .OnDelete(DeleteBehavior.Cascade);

              builder.HasOne(x => x.Restaurant)
                     .WithMany(r => r.Conversations)
                     .HasForeignKey(x => x.RestaurantId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne(x => x.Order)
                     .WithMany(o => o.Conversations)
                     .HasForeignKey(x => x.OrderId)
                     .OnDelete(DeleteBehavior.Restrict);
       }
}
