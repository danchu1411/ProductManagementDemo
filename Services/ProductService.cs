using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using Repositories;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository iProductRepository;

        public ProductService()
        {
            iProductRepository = new ProductRepository();
        }

        public void DeleteProduct(Product product) => iProductRepository.DeleteProduct(product);
        public void SaveProduct(Product product) => iProductRepository.SaveProduct(product);
        public void UpdateProduct(Product product) => iProductRepository.UpdateProduct(product);
        public Product GetProductById(int id) => iProductRepository.GetProductById(id);
        public List<Product> GetProducts() => iProductRepository.GetProducts();
    }
}
