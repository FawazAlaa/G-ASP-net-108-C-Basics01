
#region Question 

using Main;
using System;
using System.Collections.Generic;
using System.Data;
using System.Numerics;
using System.Reflection.Metadata;
using System.Xml.Serialization;

public class Program
{
    public static void Main()
    {
        List<Product> catalog = new()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
        };


        Action<Product> print = p =>
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("--- Electronics ---");

        ProductService.PrintReport(
            ProductService.SearchProducts(catalog, p => p.Category == "Electronics"),
            print);


        Console.WriteLine("\n--- Under $50 ---");

        ProductService.PrintReport(
            ProductService.SearchProducts(catalog, p => p.Price < 50),
            print);


        Console.WriteLine("\n--- In Stock ---");

        ProductService.PrintReport(
            ProductService.SearchProducts(catalog, p => p.Stock > 0),
            print);


        Console.WriteLine("\n--- Clothing Under $100 ---");

        ProductService.PrintReport(
            ProductService.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100),
            print);


        Console.WriteLine("\n--- Short Report ---");

        ProductService.PrintReport(catalog, p =>
            Console.WriteLine($"{p.Name} - ${p.Price}"));


        Console.WriteLine("\n--- Detailed Report ---");

        ProductService.PrintReport(catalog, p =>
            Console.WriteLine(
                $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


        Console.WriteLine("\n--- Summary List ---");

        foreach (string summary in ProductService.TransformProducts(
            catalog, p => $"{p.Name} (${p.Price})"))
        {
            Console.WriteLine(summary);
        }


        Console.WriteLine("\n--- Price Labels ---");

        foreach (string label in ProductService.TransformProducts(
            catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}"))
        {
            Console.WriteLine(label);
        }



        Console.WriteLine("\n--- Low-Stock Alert ---");

        ProductService.PrintReport(
            ProductService.FilterProducts(catalog, p => p.Stock < 20),
            p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
    }
}

#endregion


