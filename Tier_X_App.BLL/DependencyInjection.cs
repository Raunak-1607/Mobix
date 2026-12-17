using Microsoft.Extensions.DependencyInjection;
using Tier_X_App.BLL.Services;
using Tier_X_App.DAL;

namespace Tier_X_App.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString); // BLL wires up the DAL

            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IPhoneBrandService, PhoneBrandService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IStockService, StockService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPaymentService, PaymentService>();

            return services;
        }
    }
}
