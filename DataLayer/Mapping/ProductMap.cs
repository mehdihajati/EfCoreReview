using System;
using DomainLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Mapping;

public class ProductMap : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x=>x.Id);
        builder.Property(x=>x.ProductName).IsRequired()
               .HasMaxLength(80).HasColumnType("varchar");
        builder.Property(x=>x.ImageName).IsRequired().HasMaxLength(50);
        builder.Property(x=>x.Description).IsRequired().HasMaxLength(6000).HasColumnType("varchar");
    
    }
}
