using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _repo;
        private readonly ICompanyRepository _companyRepo;

        public BranchService(IBranchRepository repo, ICompanyRepository companyRepo)
        {
            _repo = repo;
            _companyRepo = companyRepo;
        }

        public async Task<IEnumerable<Branch>> GetBranches()
        {
            return await _repo.GetBranches();
        }

        public async Task<Branch?> GetBranchById(int id)
        {
            return await _repo.GetBranchById(id);
        }

        public async Task<IEnumerable<Branch>> GetBranchesByCompanyId(int companyId)
        {
            return await _repo.GetBranchesByCompanyId(companyId);
        }

        public async Task CreateBranch(Branch branch)
        {
            var company = await _companyRepo.GetCompanyById(branch.CompanyId);
            if (company == null)
            {
                throw new KeyNotFoundException("Company not found");
            }

            await _repo.CreateBranch(branch);
        }

        public async Task UpdateBranch(int id, Branch branch)
        {
            var existing = await _repo.GetBranchById(id);
            if (existing == null)
            {
                throw new KeyNotFoundException("Branch not found");
            }

            var company = await _companyRepo.GetCompanyById(branch.CompanyId);
            if (company == null)
            {
                throw new KeyNotFoundException("Company not found");
            }

            existing.Name = branch.Name;
            existing.Address = branch.Address;
            existing.Phone = branch.Phone;
            existing.CompanyId = branch.CompanyId;

            await _repo.UpdateBranch(existing);
        }

        public async Task DeleteBranch(int id)
        {
            var existing = await _repo.GetBranchById(id);
            if (existing == null)
            {
                throw new KeyNotFoundException("Branch not found");
            }

            await _repo.DeleteBranch(existing);
        }
    }
}
