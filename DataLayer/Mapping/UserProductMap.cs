using System;
using DomainLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Mapping;

public class UserProductMap : IEntityTypeConfiguration<UserProduct>
{
    public void Configure(EntityTypeBuilder<UserProduct> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Color).IsRequired();
        builder.HasOne(x=>x.User)
                .WithMany(x=>x.UserProducts)
                .HasForeignKey(x=>x.SellerId);
        builder.HasOne(x=>x.Product)
                .WithMany(x=>x.UserProducts)
                .HasForeignKey(x=>x.ProductId);
    }
}
