
using ECommerce.Domain.Contracts;
using ECommerce.persistence.Data.DataSeed;
using ECommerce.persistence.Data.DbContexts;
using ECommerce.persistence.Repositries;
using ECommerce.Services;
using ECommerce.Services.Abstraction;
using ECommerce.Services.MappingProfiles;
using ECommerceAPI.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Register DI Container
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
               
            });

            builder.Services.AddScoped<IDataIntializer, DataIntializer>();

            builder.Services.AddScoped<IUnitOfWork , UnitOfWork>();

            builder.Services.AddAutoMapper(X=>X.AddProfile<ProductProfile>());

            builder.Services.AddScoped<IProductService, ProductService>();
            #endregion
            var app = builder.Build();
          await  app.MigrateDataBaseAsync();
          await  app.SeedDataAsync();



            #region Configure pipeline[MiddleWares]

            // Configure the HTTP request pipeline.



            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            //app.UseAuthorization();
            app.MapControllers(); 

            #endregion

          await  app.RunAsync();
        }
    }
}
