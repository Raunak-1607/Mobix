using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly ICartItemRepository _cartItemRepo;
        private readonly IProductRepository _productRepo;

        public CartService(
            ICartRepository cartRepo,
            ICartItemRepository cartItemRepo,
            IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _productRepo = productRepo;
        }

        public async Task<Cart> GetOrCreateActiveCart(string customerId)
        {
            var cart = await _cartRepo.GetActiveCartByCustomerId(customerId);
            if (cart != null)
            {
                return cart;
            }

            cart = new Cart
            {
                CustomerId = customerId,
                CreatedAt = DateTime.UtcNow,
                Status = "Active"
            };

            await _cartRepo.CreateCart(cart);
            return cart;
        }

        public async Task<Cart> AddItemToCart(string customerId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            var product = await _productRepo.GetProductById(productId);
            if (product == null)
                throw new KeyNotFoundException("Product not found");

            var cart = await GetOrCreateActiveCart(customerId);
            var existingItem = await _cartItemRepo.GetCartItemByCartAndProduct(cart.Id, productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                await _cartItemRepo.UpdateCartItem(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _cartItemRepo.CreateCartItem(cartItem);
            }

            return (await _cartRepo.GetCartById(cart.Id))!;
        }

        public async Task UpdateCartItemQuantity(string customerId, int cartItemId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            var item = await _cartItemRepo.GetCartItemById(cartItemId);
            if (item == null || item.Cart == null)
                throw new KeyNotFoundException("Cart item not found");

            if (item.Cart.CustomerId != customerId)
                throw new UnauthorizedAccessException("You can only modify your own cart");

            item.Quantity = quantity;
            await _cartItemRepo.UpdateCartItem(item);
        }

        public async Task RemoveCartItem(string customerId, int cartItemId)
        {
            var item = await _cartItemRepo.GetCartItemById(cartItemId);
            if (item == null || item.Cart == null)
                throw new KeyNotFoundException("Cart item not found");

            if (item.Cart.CustomerId != customerId)
                throw new UnauthorizedAccessException("You can only modify your own cart");

            await _cartItemRepo.DeleteCartItem(item);
        }

        public async Task ClearCart(string customerId)
        {
            var cart = await _cartRepo.GetActiveCartByCustomerId(customerId);
            if (cart != null)
            {
                await _cartItemRepo.ClearCartItems(cart.Id);
            }
        }

        public async Task<decimal> CalculateCartTotal(string customerId)
        {
            var cart = await _cartRepo.GetActiveCartByCustomerId(customerId);
            if (cart == null || cart.CartItems.Count == 0)
                return 0m;

            decimal total = 0m;
            foreach (var item in cart.CartItems)
            {
                if (item.Product != null)
                {
                    total += item.Product.Price * item.Quantity;
                }
            }

            return total;
        }
    }
}
