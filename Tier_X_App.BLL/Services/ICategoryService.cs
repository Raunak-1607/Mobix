using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<Category?> GetCategoryById(int id);
        Task<IEnumerable<Category>> SearchCategories(string keyword);
        Task CreateCategory(Category category);
        Task UpdateCategory(int id, Category category);
        Task DeleteCategory(int id);
    }
}
