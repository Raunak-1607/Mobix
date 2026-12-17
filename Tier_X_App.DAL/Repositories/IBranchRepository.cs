using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IBranchRepository
    {
        Task<IEnumerable<Branch>> GetBranches();
        Task<Branch?> GetBranchById(int id);
        Task<IEnumerable<Branch>> GetBranchesByCompanyId(int companyId);
        Task CreateBranch(Branch branch);
        Task UpdateBranch(Branch branch);
        Task DeleteBranch(Branch branch);
    }
}
