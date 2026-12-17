using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IApplicationUserRepository
    {
        Task<IEnumerable<ApplicationUser>> GetUsers();
        Task<ApplicationUser?> GetUserById(string id);
        Task<ApplicationUser?> GetUserByEmail(string email);
        Task CreateUser(ApplicationUser user);
        Task UpdateUser(ApplicationUser user);
        Task DeleteUser(ApplicationUser user);
    }
}
