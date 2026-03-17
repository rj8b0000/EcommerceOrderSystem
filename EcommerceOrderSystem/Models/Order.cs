namespace EcommerceOrderSystem.Models;

public class Order
{
    public int Id { get; set; }
    public double Amount { get; set; }
    public string Status { get; set; }
    public DateTime OrderDate { get; set; }
}