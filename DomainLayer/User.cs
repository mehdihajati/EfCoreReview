using System;

namespace DomainLayer;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Family { get; set; }
    public string FullName => Name+Family;
    public string Email { get; set; }
    public DateTime CreationDate { get; set; }
    public List<UserProduct> UserProducts { get; set; }
    public List<Order> Orders { get; set; }
}
