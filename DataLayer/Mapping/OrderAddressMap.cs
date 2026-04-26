using System;
using DomainLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Mapping;

public class OrderAddressMap : IEntityTypeConfiguration<OrderAddress>
{
    public void Configure(EntityTypeBuilder<OrderAddress> builder)
    {
        builder.HasKey(x=>x.Id);
        builder.Property(x=>x.City).HasMaxLength(50).IsRequired();
        builder.Property(x=>x.Address)
        .HasMaxLength(1500).IsRequired()
        .HasColumnName("Add").HasColumnType("varchar");
        builder.HasOne(x=>x.Order)
                .WithOne(x=>x.OrderAddress)
                .HasForeignKey<OrderAddress>(x=>x.OrderId);
        

        

    }
}
