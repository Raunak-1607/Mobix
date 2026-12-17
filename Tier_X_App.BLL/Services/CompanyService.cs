using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;

        public CompanyService(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Company>> GetCompanies()
        {
            return await _repo.GetCompanies();
        }

        public async Task<Company?> GetCompanyById(int id)
        {
            return await _repo.GetCompanyById(id);
        }

        public async Task CreateCompany(Company company)
        {
            await _repo.CreateCompany(company);
        }

        public async Task UpdateCompany(int id, Company company)
        {
            var existing = await _repo.GetCompanyById(id);
            if (existing == null)
            {
                throw new KeyNotFoundException("Company not found");
            }

            existing.Name = company.Name;
            existing.Address = company.Address;
            existing.Phone = company.Phone;
            existing.Email = company.Email;

            await _repo.UpdateCompany(existing);
        }

        public async Task DeleteCompany(int id)
        {
            var existing = await _repo.GetCompanyById(id);
            if (existing == null)
            {
                throw new KeyNotFoundException("Company not found");
            }

            await _repo.DeleteCompany(existing);
        }
    }
}
