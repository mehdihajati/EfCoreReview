using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer;

public class UserProduct
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int SellerId { get; set; }
    public int Price { get; set; }
    public string Color { get; set; } 
    public Product Product { get; set; }
    public User User { get; set; }
    public List<OrderItem> OrderItems { get; set; }
    
}
