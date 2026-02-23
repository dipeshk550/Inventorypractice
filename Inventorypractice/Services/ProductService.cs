using System;
using System.Collections.Generic;
using System.Text;
using Inventorypractice.Model;
using Inventorypractice.Data;

namespace Inventorypractice.Services
{
    public  class ProductService
    {
        ProductRepository repo = new ProductRepository();
        public void AddProduct()
        {
            Product p = new Product();
            Console.Write("Enter Product Name: ");
            p.Name = Console.ReadLine();

            Console.Write("Enter Quantity: ");
            p.Quantity = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            p.Price = decimal.Parse(Console.ReadLine());

            repo.AddProduct(p);
            Console.WriteLine("Product Added!");

        }
        public void ShowProducts()
        {
            List<Product> products = repo.GetAllProducts();

            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id} - {p.Name} - {p.Quantity} - {p.Price}");
            }
        }
    }
}
