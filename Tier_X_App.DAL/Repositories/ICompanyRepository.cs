using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface ICompanyRepository
    {
        Task<IEnumerable<Company>> GetCompanies();
        Task<Company?> GetCompanyById(int id);
        Task CreateCompany(Company company);
        Task UpdateCompany(Company company);
        Task DeleteCompany(Company company);
    }
}
