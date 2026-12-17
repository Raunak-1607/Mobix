using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetPayments();
        Task<Payment?> GetPaymentById(int id);
        Task<IEnumerable<Payment>> GetPaymentsByOrderId(int orderId);
        Task<IEnumerable<Payment>> GetPaymentsByCustomerId(string customerId);
        Task<IEnumerable<Payment>> GetPaymentsByBranchId(int branchId);
        Task<Payment?> GetPaymentByTransactionId(string transactionId);
        Task CreatePayment(Payment payment);
        Task UpdatePayment(Payment payment);
    }
}
