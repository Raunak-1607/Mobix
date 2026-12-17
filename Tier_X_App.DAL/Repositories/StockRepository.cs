using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly AppDbContext _context;

        public StockRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Stock>> GetStocks()
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Branch)
                .ToListAsync();
        }

        public async Task<Stock?> GetStockById(int id)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Branch)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Stock>> GetStocksByBranchId(int branchId)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Branch)
                .Where(s => s.BranchId == branchId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Stock>> GetStocksByProductId(int productId)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Branch)
                .Where(s => s.ProductId == productId)
                .ToListAsync();
        }

        public async Task<Stock?> GetStockByProductAndBranch(int productId, int branchId)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Branch)
                .FirstOrDefaultAsync(s => s.ProductId == productId && s.BranchId == branchId);
        }

        public async Task<IEnumerable<Stock>> GetLowStocksByBranchId(int branchId, int threshold)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .Include(s => s.Branch)
                .Where(s => s.BranchId == branchId && s.Quantity <= threshold)
                .ToListAsync();
        }

        public async Task CreateStock(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStock(Stock stock)
        {
            _context.Stocks.Update(stock);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStock(Stock stock)
        {
            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
        }
    }
}
