using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetEmployees();
        Task<Employee?> GetEmployeeById(int id);
        Task<Employee?> GetEmployeeByUserId(string userId);
        Task<IEnumerable<Employee>> GetEmployeesByBranchId(int branchId);
        Task<Employee> CreateEmployee(string name, string email, string password, string? phone, int branchId, string designation);
        Task UpdateEmployeeDesignation(int employeeId, int managerBranchId, string newDesignation);
        Task DeleteEmployee(int employeeId, int managerBranchId);
    }
}
