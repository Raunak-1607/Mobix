using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<Category?> GetCategoryById(int id);
        Task<Category?> GetCategoryByName(string name);
        Task<IEnumerable<Category>> SearchCategories(string keyword);
        Task<bool> HasProducts(int categoryId);
        Task CreateCategory(Category category);
        Task UpdateCategory(Category category);
        Task DeleteCategory(Category category);
    }
}
