using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IApplicationUserRepository _repo;

        public ApplicationUserService(IApplicationUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task<ApplicationUser?> GetUserById(string id)
        {
            return await _repo.GetUserById(id);
        }

        public async Task<ApplicationUser?> GetUserByEmail(string email)
        {
            return await _repo.GetUserByEmail(email);
        }

        public async Task UpdateProfile(string userId, string name, string? phone)
        {
            var existing = await _repo.GetUserById(userId);
            if (existing == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name is required");
            }

            existing.Name = name.Trim();
            existing.Phone = phone?.Trim();

            await _repo.UpdateUser(existing);
        }
    }
}
