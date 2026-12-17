using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetOrderItemsByOrderId(int orderId);
        Task CreateOrderItem(OrderItem orderItem);
        Task CreateOrderItems(IEnumerable<OrderItem> orderItems);
    }
}
