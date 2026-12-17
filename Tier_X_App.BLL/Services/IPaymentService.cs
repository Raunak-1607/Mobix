using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IPaymentService
    {
        Task<IEnumerable<Payment>> GetPayments();
        Task<Payment?> GetPaymentById(int id);
        Task<IEnumerable<Payment>> GetPaymentsByOrderId(int orderId);
        Task<IEnumerable<Payment>> GetPaymentsByCustomerId(string customerId);
        Task<IEnumerable<Payment>> GetPaymentsByBranchId(int branchId);
        Task<Payment> CreatePayment(int orderId, string customerId, string paymentMethod, string? transactionId);
        Task UpdatePaymentStatus(int paymentId, string newStatus, int employeeBranchId);
    }
}
