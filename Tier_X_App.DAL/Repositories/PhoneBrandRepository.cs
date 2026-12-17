using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public class PhoneBrandRepository : IPhoneBrandRepository
    {
        private readonly AppDbContext _context;

        public PhoneBrandRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PhoneBrand>> GetPhoneBrands()
        {
            return await _context.PhoneBrands.ToListAsync();
        }

        public async Task<PhoneBrand?> GetPhoneBrandById(int id)
        {
            return await _context.PhoneBrands.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<PhoneBrand?> GetPhoneBrandByName(string name)
        {
            return await _context.PhoneBrands.FirstOrDefaultAsync(b => b.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<PhoneBrand>> SearchPhoneBrands(string keyword)
        {
            return await _context.PhoneBrands
                .Where(b => b.Name.ToLower().Contains(keyword.ToLower()))
                .ToListAsync();
        }

        public async Task<bool> HasProducts(int brandId)
        {
            return await _context.Products.AnyAsync(p => p.PhoneBrandId == brandId);
        }

        public async Task CreatePhoneBrand(PhoneBrand phoneBrand)
        {
            await _context.PhoneBrands.AddAsync(phoneBrand);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePhoneBrand(PhoneBrand phoneBrand)
        {
            _context.PhoneBrands.Update(phoneBrand);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePhoneBrand(PhoneBrand phoneBrand)
        {
            _context.PhoneBrands.Remove(phoneBrand);
            await _context.SaveChangesAsync();
        }
    }
}
