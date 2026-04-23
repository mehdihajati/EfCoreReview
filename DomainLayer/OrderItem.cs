using System;

namespace DomainLayer;

public class OrderItem
{
    public int Id { get; set; }
    public int Price { get; set; }
    public int Count { get; set; }
    public string Color { get; set; }
    // foriegnkey for UserProduct
    public int UserProductId  { get; set; }
    public UserProduct UserProduct { get; set; }
    // foriegnkey for order
    public int OrderId { get; set; }
    public Order Order { get; set; }

}
