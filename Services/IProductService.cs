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
