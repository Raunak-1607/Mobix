using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IPhoneBrandRepository _brandRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductService(
            IProductRepository repo,
            IPhoneBrandRepository brandRepo,
            ICategoryRepository categoryRepo)
        {
            _repo = repo;
            _brandRepo = brandRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _repo.GetProducts();
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _repo.GetProductById(id);
        }

        public async Task<IEnumerable<Product>> SearchProducts(string? keyword, int? brandId, int? categoryId)
        {
            return await _repo.SearchProducts(keyword, brandId, categoryId);
        }

        public async Task CreateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required");
            if (string.IsNullOrWhiteSpace(product.Model))
                throw new ArgumentException("Product model is required");
            if (product.Price <= 0)
                throw new ArgumentException("Price must be greater than zero");

            var brand = await _brandRepo.GetPhoneBrandById(product.PhoneBrandId);
            if (brand == null)
                throw new KeyNotFoundException("Phone brand not found");

            var category = await _categoryRepo.GetCategoryById(product.CategoryId);
            if (category == null)
                throw new KeyNotFoundException("Category not found");

            await _repo.CreateProduct(product);
        }

        public async Task UpdateProduct(int id, Product product)
        {
            var existing = await _repo.GetProductById(id);
            if (existing == null)
                throw new KeyNotFoundException("Product not found");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required");
            if (string.IsNullOrWhiteSpace(product.Model))
                throw new ArgumentException("Product model is required");
            if (product.Price <= 0)
                throw new ArgumentException("Price must be greater than zero");

            var brand = await _brandRepo.GetPhoneBrandById(product.PhoneBrandId);
            if (brand == null)
                throw new KeyNotFoundException("Phone brand not found");

            var category = await _categoryRepo.GetCategoryById(product.CategoryId);
            if (category == null)
                throw new KeyNotFoundException("Category not found");

            existing.Name = product.Name;
            existing.Model = product.Model;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.ImageUrl = product.ImageUrl;
            existing.PhoneBrandId = product.PhoneBrandId;
            existing.CategoryId = product.CategoryId;

            await _repo.UpdateProduct(existing);
        }

        public async Task DeleteProduct(int id)
        {
            var existing = await _repo.GetProductById(id);
            if (existing == null)
                throw new KeyNotFoundException("Product not found");

            if (await _repo.HasOrderItems(id))
                throw new InvalidOperationException("Cannot delete product with existing order history");

            await _repo.DeleteProduct(existing);
        }
    }
}
