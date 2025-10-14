using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class ItemSizeConfiguration : IEntityTypeConfiguration<ItemSize>
{
    public void Configure(EntityTypeBuilder<ItemSize> builder)
    {
        builder.Property(x => x.SizePrice).HasColumnType("decimal(18,2)");
    }
}
