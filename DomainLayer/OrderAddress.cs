using System;

namespace DomainLayer;

public class OrderAddress
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string City { get; set; }
    public string Address { get; set; }
    
    public Order Order { get; set; }

}
