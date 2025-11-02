using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDALService(this IServiceCollection services)
        {
            return services;
        }
    }
}
