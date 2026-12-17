using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetOrders();
        Task<Order?> GetOrderById(int id);
        Task<IEnumerable<Order>> GetOrdersByCustomerId(string customerId);
        Task<IEnumerable<Order>> GetOrdersByBranchId(int branchId);
        Task CreateOrder(Order order);
        Task UpdateOrder(Order order);
        Task DeleteOrder(Order order);
    }
}
