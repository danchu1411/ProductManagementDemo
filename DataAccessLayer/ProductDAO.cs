using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;

namespace DataAccessLayer
{
    public class ProductDAO
    {
        private static List<Product>? listProducts;

        static ProductDAO()
        {
            Product chai = new Product(1, "Chai", 3, 12, 18);
            Product chang = new Product(2, "Chang", 1, 23, 19);
            Product aniseed = new Product(3, "Aniseed Syrup", 2, 10, 10);

            listProducts = new List<Product> { chai, chang, aniseed };
        }

        public static List<Product>? GetProducts()
        {
            return listProducts;
        }

        public static void SaveProduct(Product product)
        {
            listProducts?.Add(product);
        }

        public static void UpdateProduct(Product product)
        {
            foreach(Product p in listProducts) 
            {
                if(p.ProductId == product.ProductId)
                {
                    p.ProductName = product.ProductName;
                    p.CategoryID = product.CategoryID;
                    p.UnitPrice = product.UnitPrice;
                    p.UnitsInStock = product.UnitsInStock;
                }
            }
        }

        public static void DeleteProduct(Product product)
        {
            foreach (Product p in listProducts)
            {
                if (p.ProductId == product.ProductId)
                {
                    listProducts.Remove(p);
                    break;
                }
            }
        }

        public static Product? GetProductById(int productId)
        {
            foreach (Product p in listProducts)
            {
                if (p.ProductId == productId)
                {
                    return p;
                }
            }
            return null;
        }
    }
}