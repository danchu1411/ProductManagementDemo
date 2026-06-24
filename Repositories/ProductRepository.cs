using BusinessObjects;
using DataAccessLayer;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        public void DeleteProduct(Product product) => ProductDAO.DeleteProduct(product);
        public void SaveProduct(Product product) => ProductDAO.SaveProduct(product);
        public void UpdateProduct(Product product) => ProductDAO.UpdateProduct(product);
        public Product GetProductById(int product) => ProductDAO.GetProductById(product);
        public List<Product> GetProducts() => ProductDAO.GetProducts();
    }
}
