using DataAccessLayer.Data;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DataAccessLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDALService(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ProductsConnection");
            if (connectionString == null)
            {
                throw new ArgumentNullException(nameof(connectionString));
            }
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            });

            services.AddTransient<IProductsRepository, ProductsRepository>();
            return services;
        }

        public static async Task<IServiceProvider> InitializeDatabase<TLogCategoryName>(this IServiceProvider services)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            var logger = services.GetRequiredService<ILogger<TLogCategoryName>>();
            await DatabaseInitializer.InitializeAsync(services, logger);

            return services;
        }
    }
}
