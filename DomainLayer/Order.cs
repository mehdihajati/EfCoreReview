using System;

namespace DomainLayer;

public class Order
{
public int Id { get; set; }
public bool  IsPay { get; set; }
public DateTime FinallyDate { get; set; }
public int UserId { get; set; }
public User User { get; set; }
public List<OrderItem> OrderItems { get; set; }
public OrderAddress OrderAddress { get; set; }
}
