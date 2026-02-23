using System;
using System.Collections.Generic;
using System.Text;
using Inventorypractice.Services;

namespace InventoryPractice.Utils
{
    public class Menu
    {
        ProductService service = new ProductService();

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Exit");

                Console.Write("Choose: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        service.AddProduct();
                        break;
                    case 2:
                        service.ShowProducts();
                        break;
                    case 3:
                        return;
                }
            }
        }
    }
}