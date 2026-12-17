using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetCartItemById(int id);
        Task<IEnumerable<CartItem>> GetCartItemsByCartId(int cartId);
        Task<CartItem?> GetCartItemByCartAndProduct(int cartId, int productId);
        Task CreateCartItem(CartItem cartItem);
        Task UpdateCartItem(CartItem cartItem);
        Task DeleteCartItem(CartItem cartItem);
        Task ClearCartItems(int cartId);
    }
}
