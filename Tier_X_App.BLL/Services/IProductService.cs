using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProducts();
        Task<Product?> GetProductById(int id);
        Task<IEnumerable<Product>> SearchProducts(string? keyword, int? brandId, int? categoryId);
        Task CreateProduct(Product product);
        Task UpdateProduct(int id, Product product);
        Task DeleteProduct(int id);
    }
}
