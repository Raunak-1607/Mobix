using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IPhoneBrandService
    {
        Task<IEnumerable<PhoneBrand>> GetPhoneBrands();
        Task<PhoneBrand?> GetPhoneBrandById(int id);
        Task<IEnumerable<PhoneBrand>> SearchPhoneBrands(string keyword);
        Task CreatePhoneBrand(PhoneBrand phoneBrand);
        Task UpdatePhoneBrand(int id, PhoneBrand phoneBrand);
        Task DeletePhoneBrand(int id);
    }
}
