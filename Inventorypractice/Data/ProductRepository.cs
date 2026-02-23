using System;
using System.Collections.Generic;
using System.Text;
using Inventorypractice.Model;
using Microsoft.Data.SqlClient;

namespace Inventorypractice.Data
{
    public class ProductRepository
    {
        DbHelper db = new DbHelper();
        public void AddProduct(Model.Product product)
        // Implementation goes here
        // Example: db.InsertProduct(product);
        {
         using (SqlConnection con = db.GetConnection())
            {
             string query = "INSERT INTO Products (Name, Quantity, Price) VALUES (@Name, @Quantity, @Price)";
             SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                con.Open();
                cmd.ExecuteNonQuery();
             }
           }
        public List<Product> GetAllProducts()
        { 
            List<Product> list = new List<Product>();
            using (SqlConnection con = db.GetConnection())
            { 
            string query = "SELECT * FROM Products";
            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                {
                    list .Add(new Product {
                        Id = (int)reader["Id"],
                        Name = reader["Name"]?.ToString() ?? string.Empty,
                        Quantity = (int)reader["Quantity"],
                        Price = (decimal)reader["Price"]

                    });

            }

        }
            return list;

        }
    }
}
