using EcommerceOrderSystem.Models;

namespace EcommerceOrderSystem;
public class Program
{
    public static void Main(string[] args)
    {
        List<Customer> customers = new List<Customer>
        {
            new Customer
            {
                Id = 1,
                Name = "Rudraksh",
                City = "Ahmedabad",
                Orders = new List<Order>
                {
                    new Order { Id = 1, Amount = 1200, Status = "Completed", OrderDate = DateTime.Now.AddDays(-2) },
                    new Order { Id = 2, Amount = 500, Status = "Pending", OrderDate = DateTime.Now.AddDays(-10) }
                }
            },
            new Customer
            {
                Id = 2,
                Name = "Amit",
                City = "Mumbai",
                Orders = new List<Order>
                {
                    new Order { Id = 3, Amount = 3000, Status = "Completed", OrderDate = DateTime.Now.AddDays(-1) }
                }
            },
            new Customer
            {
                Id = 3,
                Name = "Dhruv",
                City = "Ahmedabad",
                Orders = new List<Order>
                {
                    new Order { Id = 4, Amount = 200, Status = "Pending", OrderDate = DateTime.Now.AddDays(-3) }
                }
            }
        };
        
        //Task 1 - Printing Customer Outside Ahmedabad
        var result = customers.Where(customer => customer.City == "Ahmedabad");
        Console.WriteLine("** Printing Ahmedabad customers **");
        foreach (var customer in result)
        {
            Console.WriteLine(customer.Name);
        }
        //Task 2 - Printing Customer having at least 1 order greater than 1000
        var result2 = customers.Where(customer => customer.Orders.Any(order => order.Amount > 1000));
        Console.WriteLine("** Printing Customers having order greater then 1000 **");
        foreach (var customer in result2)
        {
            Console.WriteLine(customer.Name);
        }
        //Task 3 - Customers where ALL Orders are Completed
        var result3 = customers.Where(customer => customer.Orders.All(order => order.Status == "Completed"));
        Console.WriteLine("** Printing Customers where all orders are completed **");
        foreach (var customer in result3)
        {
            Console.WriteLine(customer.Name);
        }
        //Task 4 - Gell All Recent Orders (Last 5 days)
        var result4 = customers.SelectMany(customer => customer.Orders.Where(order => order.OrderDate > DateTime.Now.AddDays(-5)));
        Console.WriteLine("** Printing Recents Orders of Last 5 Days **");
        foreach (var customer in result4)
        {
            Console.WriteLine(customer.OrderDate);
        }
        // Task 5 - Get the total order amount per customer 
        var totalAmountPerCustomer = customers.Select(customer => new
        {
            Name = customer.Name,
            Amount = customer.Orders.Sum(order => order.Amount),
        });
        Console.WriteLine("** Getting Total Order Amount Per Customer **");
        foreach (var total in totalAmountPerCustomer)
        {
            Console.WriteLine("Customer Name: " + total.Name);
            Console.WriteLine("Customer Amount: " + total.Amount);
        }
        //Task 6 - Get Customer From Ahmedabad Having any Completed Order But Amount Should be greater then 500
        var selectedCustomer = customers.Where(customer => customer.City == "Ahmedabad" && customer.Orders.Any(order => order.Status == "Completed") && customer.Orders.Any(order => order.Amount > 500));
        Console.WriteLine("** Selected Customer From Ahmedabad **");
        foreach (var customer in selectedCustomer)
        {
            Console.WriteLine(customer.Name);
        }
        //Task 7 - Get Highest Money Spended Customer
        var topCustomer = customers
            .Select(customer => new
            {
                Customer = customer,
                Total = customer.Orders.Sum(o => o.Amount)
            })
            .OrderByDescending(x => x.Total)
            .FirstOrDefault();
        Console.WriteLine("** Getting Highest Money Spended Customer **");
        Console.WriteLine("Top Customer Name: " + topCustomer.Customer.Name);
        Console.WriteLine("Top Customer Amount: " + topCustomer.Total);
    }
}

