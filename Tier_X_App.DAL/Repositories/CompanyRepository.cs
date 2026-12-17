using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext _context;

        public CompanyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Company>> GetCompanies()
        {
            return await _context.Companies.Include(c => c.Branches).ToListAsync();
        }

        public async Task<Company?> GetCompanyById(int id)
        {
            return await _context.Companies.Include(c => c.Branches).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task CreateCompany(Company company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCompany(Company company)
        {
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCompany(Company company)
        {
            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
        }
    }
}
