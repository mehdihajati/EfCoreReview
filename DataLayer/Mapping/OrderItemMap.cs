using System;
using DomainLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Mapping;

public class OrderItemMap : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x=>x.Id);
        builder.Property(x=>x.Price).IsRequired();
        builder.Property(x=>x.Color).HasMaxLength(50).IsRequired();
        // when order deletes order items will be deleted too!
        builder.HasOne(x=>x.Order)
                .WithMany(x=>x.OrderItems)
                .HasForeignKey(x=>x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x=>x.UserProduct)
                .WithMany(x=>x.OrderItems)
                .HasForeignKey(x=>x.UserProductId);
    }
}
