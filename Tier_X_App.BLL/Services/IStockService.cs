using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IStockService
    {
        Task<IEnumerable<Stock>> GetStocks();
        Task<Stock?> GetStockById(int id);
        Task<IEnumerable<Stock>> GetStocksByBranchId(int branchId);
        Task<IEnumerable<Stock>> GetStocksByProductId(int productId);
        Task<Stock?> GetStockByProductAndBranch(int productId, int branchId);
        Task<IEnumerable<Stock>> GetLowStocksByBranchId(int branchId, int threshold = 5);
        Task<Stock> AddOrCreateStock(int productId, int branchId, int quantity);
        Task UpdateStockQuantity(int stockId, int quantity, int employeeBranchId);
    }
}
