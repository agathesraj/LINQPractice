using System;
using System.Collections.Generic;

namespace LINQMasteryTests.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public List<int> ProductIds { get; set; }
        public DateTime OrderDate { get; set; }
    }

    public static partial class SampleData
    {
        public static List<Product> GetProducts() => new List<Product>
        {
            new Product { Id = 1, Name = "Book", Category = "Stationery", Price = 12.99m, Stock = 100 },
            new Product { Id = 2, Name = "Pen", Category = "Stationery", Price = 1.99m, Stock = 200 },
            new Product { Id = 3, Name = "Laptop", Category = "Electronics", Price = 899.99m, Stock = 10 },
            new Product { Id = 4, Name = "Calculator", Category = "Electronics", Price = 19.99m, Stock = 50 },
            new Product { Id = 5, Name = "Backpack", Category = "Accessories", Price = 49.99m, Stock = 30 }
        };

        public static List<Order> GetOrders() => new List<Order>
        {
            new Order { Id = 1, StudentId = 1, ProductIds = new List<int> { 1, 2 }, OrderDate = DateTime.Today.AddDays(-10) },
            new Order { Id = 2, StudentId = 2, ProductIds = new List<int> { 3 }, OrderDate = DateTime.Today.AddDays(-5) },
            new Order { Id = 3, StudentId = 3, ProductIds = new List<int> { 2, 4 }, OrderDate = DateTime.Today.AddDays(-2) },
            new Order { Id = 4, StudentId = 4, ProductIds = new List<int> { 5, 1 }, OrderDate = DateTime.Today.AddDays(-1) },
            new Order { Id = 5, StudentId = 5, ProductIds = new List<int> { 3, 4, 5 }, OrderDate = DateTime.Today }
        };
    }
}
