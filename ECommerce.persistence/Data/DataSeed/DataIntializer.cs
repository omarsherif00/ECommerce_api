using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.persistence.Data.DataSeed
{
    public class DataIntializer : IDataIntializer
    {
        private readonly StoreDbContext _dbContext;

        public DataIntializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task InitializeAsync()
        {

            try {
                var hasProducts =await _dbContext.Products.AnyAsync();
                var hasBrands = await _dbContext.ProductBrands.AnyAsync();
                var hasTypes = await _dbContext.ProductTypes.AnyAsync();

                if (hasProducts && hasTypes && hasBrands)
                    return;


                if (!hasBrands) {
                  await  SeedDataFromJson<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                }

                if (!hasTypes) {

                    await SeedDataFromJson<ProductType, int>("types.json", _dbContext.ProductTypes);

                }

               await _dbContext.SaveChangesAsync();

                if (!hasProducts)
                {
                  await  SeedDataFromJson<Product, int>("products.json", _dbContext.Products);
                  await  _dbContext.SaveChangesAsync();

                }


            }
            catch (Exception ex) {
                Console.WriteLine($"An error occurred during data initialization: {ex.Message}");
            }
        }


        private async Task SeedDataFromJson<T, TKey>(string fileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            var filePath = @"..\ECommerce.persistence\Data\DataSeed\JsonFiles\" + fileName;
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"The file {fileName} was not found at path {filePath}");

            try
            {
                //var data =File.ReadAllText(filePath);

                var dataStream = File.OpenRead(filePath);

                var data =await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions
                {

                    PropertyNameCaseInsensitive = true

                });

                if (data is not null)
                {
                  await  dbset.AddRangeAsync(data);

                }
            }
            catch (Exception ex) { 
            
                Console.WriteLine($"An error occurred while seeding data from {fileName}: {ex.Message}");
            }
    }
    }
}