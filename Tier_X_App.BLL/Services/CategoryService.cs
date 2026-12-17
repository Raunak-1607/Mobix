using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _repo.GetCategories();
        }

        public async Task<Category?> GetCategoryById(int id)
        {
            return await _repo.GetCategoryById(id);
        }

        public async Task<IEnumerable<Category>> SearchCategories(string keyword)
        {
            return await _repo.SearchCategories(keyword);
        }

        public async Task CreateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name is required");

            var duplicate = await _repo.GetCategoryByName(category.Name.Trim());
            if (duplicate != null)
                throw new InvalidOperationException("Category name already exists");

            category.Name = category.Name.Trim();
            await _repo.CreateCategory(category);
        }

        public async Task UpdateCategory(int id, Category category)
        {
            var existing = await _repo.GetCategoryById(id);
            if (existing == null)
                throw new KeyNotFoundException("Category not found");

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name is required");

            var duplicate = await _repo.GetCategoryByName(category.Name.Trim());
            if (duplicate != null && duplicate.Id != id)
                throw new InvalidOperationException("Category name already exists");

            existing.Name = category.Name.Trim();
            await _repo.UpdateCategory(existing);
        }

        public async Task DeleteCategory(int id)
        {
            var existing = await _repo.GetCategoryById(id);
            if (existing == null)
                throw new KeyNotFoundException("Category not found");

            if (await _repo.HasProducts(id))
                throw new InvalidOperationException("Cannot delete category because it is referenced by existing products");

            await _repo.DeleteCategory(existing);
        }
    }
}
