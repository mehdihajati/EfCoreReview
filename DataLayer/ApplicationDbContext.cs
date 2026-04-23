using DataLayer.Mapping;
using DomainLayer;
using Microsoft.EntityFrameworkCore;
namespace DataLayer;

public class ApplicationDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("User ID=postgres;Password=Mh1379777;Host=LocalHost;Port=5432;DataBase=EfCorereview");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("TestProject");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderAddress> OrderAddreses { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserProduct> UserProducts { get; set; }
 
}
