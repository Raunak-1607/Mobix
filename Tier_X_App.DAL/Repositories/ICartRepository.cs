using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartById(int id);
        Task<Cart?> GetActiveCartByCustomerId(string customerId);
        Task CreateCart(Cart cart);
        Task UpdateCart(Cart cart);
        Task DeleteCart(Cart cart);
    }
}
