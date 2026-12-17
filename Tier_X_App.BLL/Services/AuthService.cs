using System.Security.Cryptography;
using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IApplicationUserRepository _userRepo;

        public AuthService(IApplicationUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ApplicationUser> RegisterCustomer(string name, string email, string password, string? phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters long");

            var existingUser = await _userRepo.GetUserByEmail(email.Trim().ToLower());
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email is already registered");
            }

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                Name = name.Trim(),
                Email = email.Trim().ToLower(),
                PasswordHash = HashPassword(password),
                Role = "Customer",
                Phone = phone?.Trim()
            };

            await _userRepo.CreateUser(user);
            return user;
        }

        public async Task<ApplicationUser?> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _userRepo.GetUserByEmail(email.Trim().ToLower());
            if (user == null)
                return null;

            if (!VerifyPassword(password, user.PasswordHash))
                return null;

            return user;
        }

        public async Task ChangePassword(string userId, string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                throw new ArgumentException("New password must be at least 6 characters long");

            var user = await _userRepo.GetUserById(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            if (!VerifyPassword(currentPassword, user.PasswordHash))
                throw new UnauthorizedAccessException("Current password is incorrect");

            user.PasswordHash = HashPassword(newPassword);
            await _userRepo.UpdateUser(user);
        }

        public string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
