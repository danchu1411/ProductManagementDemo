using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;

namespace Services
{
    public interface IProductService
    {
        public void SaveProduct(Product product);
        public void DeleteProduct(Product product);
        public void UpdateProduct(Product product);
        public Product GetProductById(int id);
        public List<Product> GetProducts();
    }
}
