using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IAuthService
    {
        Task<ApplicationUser> RegisterCustomer(string name, string email, string password, string? phone);
        Task<ApplicationUser?> Login(string email, string password);
        Task ChangePassword(string userId, string currentPassword, string newPassword);
        string HashPassword(string password);
        bool VerifyPassword(string password, string storedHash);
    }
}
