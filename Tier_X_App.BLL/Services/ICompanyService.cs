using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface ICompanyService
    {
        Task<IEnumerable<Company>> GetCompanies();
        Task<Company?> GetCompanyById(int id);
        Task CreateCompany(Company company);
        Task UpdateCompany(int id, Company company);
        Task DeleteCompany(int id);
    }
}
