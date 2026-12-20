using System;
using System.Collections.Generic;

namespace ShopMaster
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new List<Product>()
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

            // 1. All Electronics products
            Console.WriteLine("--- Electronics ---");
            foreach (Product p in SearchProducts(catalog, p => p.Category == "Electronics"))
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            // 2. Products cheaper than $50
            Console.WriteLine("\n--- Under $50 ---");
            foreach (Product p in SearchProducts(catalog, p => p.Price < 50))
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            // 3. Products that are in stock (Stock > 0)
            Console.WriteLine("\n--- In Stock ---");
            foreach (Product p in SearchProducts(catalog, p => p.Stock > 0))
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            // 4. Clothing products under $100
            Console.WriteLine("\n--- Clothing Under $100 ---");
            foreach (Product p in SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100))
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");


            // Task 03.1: Print Reports
            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));






            // Task 03.2: Transform Products
            Console.WriteLine("\n--- Summary List ---");
            List<string> summaryList = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string item in summaryList)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n--- Price Labels ---");
            List<string> priceLabels = TransformProducts(catalog, p =>
            {
                if (p.Price > 100)
                    return $"{p.Name}: Expensive!";
                else
                    return $"{p.Name}: Affordable";
            });
            foreach (string label in priceLabels)
            {
                Console.WriteLine(label);
            }

            // Task 03.3: Filter Products
            Console.WriteLine("\n--- Low-Stock Alert ---");
            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
        }

        // Built-in delegate: Func<Product, bool> takes a Product and returns bool (true/false)
        static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }


        static void PrintReport(List<Product> product, Action<Product> AC)
        {
            foreach(Product z in product)
            {
                AC(z);
            }
        }

        static List<string> TransformProducts(List<Product> product,Func<Product,string> fc)
        {
            List<string> temp = new List<string>();
            foreach (Product z in product )
            {
                temp.Add(fc(z));
            }

            return temp;
        }

        static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (condition(p))
                {
                    result.Add(p);
                }
            }
            return result;
        }



    }

}