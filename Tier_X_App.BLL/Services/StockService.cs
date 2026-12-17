using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repo;
        private readonly IProductRepository _productRepo;
        private readonly IBranchRepository _branchRepo;

        public StockService(
            IStockRepository repo,
            IProductRepository productRepo,
            IBranchRepository branchRepo)
        {
            _repo = repo;
            _productRepo = productRepo;
            _branchRepo = branchRepo;
        }

        public async Task<IEnumerable<Stock>> GetStocks()
        {
            return await _repo.GetStocks();
        }

        public async Task<Stock?> GetStockById(int id)
        {
            return await _repo.GetStockById(id);
        }

        public async Task<IEnumerable<Stock>> GetStocksByBranchId(int branchId)
        {
            return await _repo.GetStocksByBranchId(branchId);
        }

        public async Task<IEnumerable<Stock>> GetStocksByProductId(int productId)
        {
            return await _repo.GetStocksByProductId(productId);
        }

        public async Task<Stock?> GetStockByProductAndBranch(int productId, int branchId)
        {
            return await _repo.GetStockByProductAndBranch(productId, branchId);
        }

        public async Task<IEnumerable<Stock>> GetLowStocksByBranchId(int branchId, int threshold = 5)
        {
            return await _repo.GetLowStocksByBranchId(branchId, threshold);
        }

        public async Task<Stock> AddOrCreateStock(int productId, int branchId, int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative");

            var product = await _productRepo.GetProductById(productId);
            if (product == null)
                throw new KeyNotFoundException("Product not found");

            var branch = await _branchRepo.GetBranchById(branchId);
            if (branch == null)
                throw new KeyNotFoundException("Branch not found");

            var existing = await _repo.GetStockByProductAndBranch(productId, branchId);
            if (existing != null)
            {
                existing.Quantity += quantity;
                await _repo.UpdateStock(existing);
                return existing;
            }

            var stock = new Stock
            {
                ProductId = productId,
                BranchId = branchId,
                Quantity = quantity
            };

            await _repo.CreateStock(stock);
            return stock;
        }

        public async Task UpdateStockQuantity(int stockId, int quantity, int employeeBranchId)
        {
            if (quantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative");

            var existing = await _repo.GetStockById(stockId);
            if (existing == null)
                throw new KeyNotFoundException("Stock record not found");

            if (existing.BranchId != employeeBranchId)
                throw new UnauthorizedAccessException("You can only manage stock for your assigned branch");

            existing.Quantity = quantity;
            await _repo.UpdateStock(existing);
        }
    }
}
