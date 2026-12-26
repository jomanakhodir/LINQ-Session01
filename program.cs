using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Product> ProductList = Data.GetProducts();
        List<Customer> CustomerList = Data.GetCustomers();

        Console.WriteLine("--- Q01 ---");
        var seafood = ProductList.Where(p => p.Category == "Seafood");
        foreach (var p in seafood)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        Console.WriteLine("--- Q02 ---");
        var names = ProductList.Select(p => p.ProductName).ToList();
        foreach (var name in names)
            Console.WriteLine(name);

        Console.WriteLine("--- Q03 ---");
        var byPrice = ProductList.OrderBy(p => p.UnitPrice);
        foreach (var p in byPrice)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        Console.WriteLine("--- Q04 ---");
        var between = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
        foreach (var p in between)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        Console.WriteLine("--- Q05 ---");
        var condiments = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
        foreach (var p in condiments)
            Console.WriteLine(p.ProductName);

        Console.WriteLine("--- Q06 ---");
        var statusList = ProductList.Select(p => new
        {
            Name = p.ProductName,
            Price = p.UnitPrice,
            StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
        });
        foreach (var item in statusList)
            Console.WriteLine(item);

        Console.WriteLine("--- Q07 ---");
        var numbered = ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");
        Console.WriteLine(string.Join(", ", numbered));

        Console.WriteLine("--- Q08 ---");
        var sorted = ProductList.OrderBy(p => p.Category)
                                .ThenByDescending(p => p.UnitPrice);
        foreach (var p in sorted)
            Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

        Console.WriteLine("--- Q09 ---");
        var beverages = ProductList.Where(p => p.Category == "Beverages")
                                   .OrderByDescending(p => p.UnitsInStock);
        foreach (var p in beverages)
            Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

        Console.WriteLine("--- Q10 ---");
        var orders = from c in CustomerList
                     from o in c.Orders
                     where o.OrderDate.Year >= 1997
                     select new { c.CustomerID, o.OrderDate };
        foreach (var o in orders)
            Console.WriteLine($"{o.CustomerID} - {o.OrderDate:yyyy-MM-dd}");

        Console.WriteLine("--- Q11 ---");
        var positions = ProductList.Select((p, index) => new { Position = index + 1, p.ProductName });
        foreach (var item in positions)
            Console.WriteLine($"{item.Position}. {item.ProductName}");

        Console.WriteLine("--- Q12 ---");
        string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
        var words = Arr.OrderBy(w => w.Length)
                       .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var word in words)
            Console.WriteLine(word);

        Console.WriteLine("--- Q13 ---");
        string[] digits = { "zero", "one", "two", "three", "four",
                            "five", "six", "seven", "eight", "nine" };
        var result = digits.Where(d => d.Length > 1 && d[1] == 'i')
                           .Reverse()
                           .ToList();
        foreach (var digit in result)
            Console.WriteLine(digit);
    }
}


class Product
{
    public string ProductName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
}

class Order
{
    public DateTime OrderDate { get; set; }
}

class Customer
{
    public string CustomerID { get; set; } = "";
    public List<Order> Orders { get; set; } = new List<Order>();
}

static class Data
{
    public static List<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
            new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
            new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
            new Product { ProductName = "Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
            new Product { ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 31 },
            new Product { ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 }
        };
    }

    public static List<Customer> GetCustomers()
    {
        return new List<Customer>
        {
            new Customer
            {
                CustomerID = "ALFKI",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1996, 8, 25) },
                    new Order { OrderDate = new DateTime(1997, 10, 3) }
                }
            },
            new Customer
            {
                CustomerID = "ANATR",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1998, 3, 4) }
                }
            }
        };
    }
}