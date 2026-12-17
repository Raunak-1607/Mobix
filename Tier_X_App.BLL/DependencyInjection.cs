using Microsoft.Extensions.DependencyInjection;
using Tier_X_App.DAL;

namespace Tier_X_App.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString); // BLL wires up the DAL
            return services;
        }
    }
}
