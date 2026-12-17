using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class PhoneBrandService : IPhoneBrandService
    {
        private readonly IPhoneBrandRepository _repo;

        public PhoneBrandService(IPhoneBrandRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PhoneBrand>> GetPhoneBrands()
        {
            return await _repo.GetPhoneBrands();
        }

        public async Task<PhoneBrand?> GetPhoneBrandById(int id)
        {
            return await _repo.GetPhoneBrandById(id);
        }

        public async Task<IEnumerable<PhoneBrand>> SearchPhoneBrands(string keyword)
        {
            return await _repo.SearchPhoneBrands(keyword);
        }

        public async Task CreatePhoneBrand(PhoneBrand phoneBrand)
        {
            if (string.IsNullOrWhiteSpace(phoneBrand.Name))
                throw new ArgumentException("Brand name is required");

            var duplicate = await _repo.GetPhoneBrandByName(phoneBrand.Name.Trim());
            if (duplicate != null)
                throw new InvalidOperationException("Brand name already exists");

            phoneBrand.Name = phoneBrand.Name.Trim();
            await _repo.CreatePhoneBrand(phoneBrand);
        }

        public async Task UpdatePhoneBrand(int id, PhoneBrand phoneBrand)
        {
            var existing = await _repo.GetPhoneBrandById(id);
            if (existing == null)
                throw new KeyNotFoundException("Phone brand not found");

            if (string.IsNullOrWhiteSpace(phoneBrand.Name))
                throw new ArgumentException("Brand name is required");

            var duplicate = await _repo.GetPhoneBrandByName(phoneBrand.Name.Trim());
            if (duplicate != null && duplicate.Id != id)
                throw new InvalidOperationException("Brand name already exists");

            existing.Name = phoneBrand.Name.Trim();
            await _repo.UpdatePhoneBrand(existing);
        }

        public async Task DeletePhoneBrand(int id)
        {
            var existing = await _repo.GetPhoneBrandById(id);
            if (existing == null)
                throw new KeyNotFoundException("Phone brand not found");

            if (await _repo.HasProducts(id))
                throw new InvalidOperationException("Cannot delete brand because it is referenced by existing products");

            await _repo.DeletePhoneBrand(existing);
        }
    }
}
