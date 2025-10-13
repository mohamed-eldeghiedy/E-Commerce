using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace E_Commerce.Persistence.DbInitializers
{
    internal class DbInitializer(ApplicationDbContext dbContext) : IDbInitializer
    { 
        public async Task InitializerAsync()
        {
            if (( await dbContext.Database.GetPendingMigrationsAsync()).Any() )
                await dbContext.Database.MigrateAsync();
            if (!dbContext.ProductBrands.Any())
            { 
                var BrandsData = await File.ReadAllTextAsync(@"..\Infrastructure\E-Commerce.Persistence\Context\DateSeed\brands.json");
                var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandsData);
                if (Brands != null && Brands.Any())
                {
                    await dbContext.ProductBrands.AddRangeAsync(Brands);
                   
                }
                await dbContext.SaveChangesAsync();

            }

            if (!dbContext.ProductTypes.Any())
            {
                var TypesData = await File.ReadAllTextAsync(@"..\Infrastructure\E-Commerce.Persistence\Context\DateSeed\types.json");
                var Types = JsonSerializer.Deserialize<List<ProductType>>(TypesData);
                if (Types != null && Types.Any())
                {
                    await dbContext.ProductTypes.AddRangeAsync(Types);

                }
                await dbContext.SaveChangesAsync();

            }




            if (!dbContext.Products.Any())
            {
                var ProductData = await File.ReadAllTextAsync(@"..\Infrastructure\E-Commerce.Persistence\Context\DateSeed\products.json");
                var Products = JsonSerializer.Deserialize<List<Product>>(ProductData);
                if (Products != null && Products.Any())
                {
                    await dbContext.Products.AddRangeAsync(Products);

                }
                await dbContext.SaveChangesAsync();

            }
        }
    }
}
