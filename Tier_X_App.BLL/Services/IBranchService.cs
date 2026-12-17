using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IBranchService
    {
        Task<IEnumerable<Branch>> GetBranches();
        Task<Branch?> GetBranchById(int id);
        Task<IEnumerable<Branch>> GetBranchesByCompanyId(int companyId);
        Task CreateBranch(Branch branch);
        Task UpdateBranch(int id, Branch branch);
        Task DeleteBranch(int id);
    }
}
