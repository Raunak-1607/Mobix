using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface ICartService
    {
        Task<Cart> GetOrCreateActiveCart(string customerId);
        Task<Cart> AddItemToCart(string customerId, int productId, int quantity);
        Task UpdateCartItemQuantity(string customerId, int cartItemId, int quantity);
        Task RemoveCartItem(string customerId, int cartItemId);
        Task ClearCart(string customerId);
        Task<decimal> CalculateCartTotal(string customerId);
    }
}
