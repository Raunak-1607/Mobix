using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly AppDbContext _context;

        public ApplicationUserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsers()
        {
            return await _context.ApplicationUsers.Include(u => u.Employee).ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserById(string id)
        {
            return await _context.ApplicationUsers
                .Include(u => u.Employee)
                .ThenInclude(e => e!.Branch)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ApplicationUser?> GetUserByEmail(string email)
        {
            return await _context.ApplicationUsers
                .Include(u => u.Employee)
                .ThenInclude(e => e!.Branch)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task CreateUser(ApplicationUser user)
        {
            await _context.ApplicationUsers.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUser(ApplicationUser user)
        {
            _context.ApplicationUsers.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUser(ApplicationUser user)
        {
            _context.ApplicationUsers.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
