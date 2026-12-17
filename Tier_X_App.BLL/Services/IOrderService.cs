using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrders();
        Task<Order?> GetOrderById(int id);
        Task<IEnumerable<Order>> GetOrdersByCustomerId(string customerId);
        Task<IEnumerable<Order>> GetOrdersByBranchId(int branchId);
        Task<Order> CheckoutFromCart(string customerId, int branchId, string shippingAddress);
        Task UpdateOrderStatus(int orderId, string newStatus, int employeeBranchId);
        Task CancelCustomerOrder(int orderId, string customerId);
    }
}
