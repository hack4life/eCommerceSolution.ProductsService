using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DataAccessLayer.Data
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider, ILogger? logger = null)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Apply migrations
                await db.Database.MigrateAsync();
                await SeedData.InitializeAsync(db);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occured while initializing the database.");
                throw;
            }
        }


    }
}
