using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IPhoneBrandRepository
    {
        Task<IEnumerable<PhoneBrand>> GetPhoneBrands();
        Task<PhoneBrand?> GetPhoneBrandById(int id);
        Task<PhoneBrand?> GetPhoneBrandByName(string name);
        Task<IEnumerable<PhoneBrand>> SearchPhoneBrands(string keyword);
        Task<bool> HasProducts(int brandId);
        Task CreatePhoneBrand(PhoneBrand phoneBrand);
        Task UpdatePhoneBrand(PhoneBrand phoneBrand);
        Task DeletePhoneBrand(PhoneBrand phoneBrand);
    }
}
