using ECommerce.Domain.Contracts;
using ECommerce.persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace ECommerceAPI.Extensions
{
    public static class WebApplicationRegister
    {
        public static async Task<WebApplication> MigrateDataBaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

            var pendingMigrations=await dbContext.Database.GetAppliedMigrationsAsync();

            if (pendingMigrations.Any())
            {
                dbContext.Database.Migrate();
            }
            return app;
        }

        public static async Task<WebApplication> SeedDataAsync(this WebApplication app) {

            using var scope = app.Services.CreateScope();

            var dataIntializer = scope.ServiceProvider.GetRequiredService<IDataIntializer>();
          await   dataIntializer.InitializeAsync();
            return app;
        }
    }
}
