using System;
using DomainLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Mapping;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.Id);
        builder.HasIndex(b => new { b.Name, b.Email, b.Family }).IsUnique();
        builder.Property(x => x.Name).
                IsRequired(false).
                HasMaxLength(50);
        builder.Property(x => x.Family).
                IsRequired().
                HasMaxLength(50);
        builder.Property(x => x.CreationDate).HasDefaultValueSql("CURRENT_DATE");
        builder.Ignore(x => x.FullName);
        builder.HasData(new List<User>()
                {
                    new User()
                    {
                        Id = 1,
                        Name = "Ali",
                        Family = "Ahmadi",
                        Email = "ali.ahmadi@example.com",
                        CreationDate = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc)
                    },
                    new User()
                    {
                        Id = 2,
                        Name = "Sara",
                        Family = "Mohammadi",
                        Email = "sara.mohammadi@example.com",
                        CreationDate = new DateTime(2024, 01, 02, 0, 0, 0, DateTimeKind.Utc)
                    }
                });



    }
}
