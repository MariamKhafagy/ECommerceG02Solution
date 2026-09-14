using ECommerce.Persistence.Contexts;
using ECommerceG02.Domain.Contracts.Seed;
using ECommerceG02.Domain.Models.Identity;
using ECommerceG02.Domain.Models.Products;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Seed
{
    public class DataSeeding(StoreDbContext context ,UserManager<ApplicationUser> userManager
         , RoleManager<IdentityRole> roleManager , StoreIdentityDbContext identityDbContext) : IDataSeeding
    {
        
        public async Task DataSeedAsync()
        {
            var PendingMigrations = await context.Database.GetPendingMigrationsAsync();
           if (PendingMigrations.Any())
                context.Database.Migrate();

            if (!context.ProductBrands.Any())
            {
                var ProductBrandData =await File.ReadAllTextAsync(@"..\Infrastructure\ECommerce.Persistence\Data\brands.json");
                var ProductBrands = JsonSerializer.Deserialize<List<ProductBrand>>(ProductBrandData);

                if (ProductBrands is not null && ProductBrands.Any())
                {
                    context.ProductBrands.AddRange(ProductBrands);
                }
            }

            if (!context.ProductTypes.Any())
            {
                var ProductTypeData =await File.ReadAllTextAsync(@"..\Infrastructure\ECommerce.Persistence\Data\types.json");
                var ProductTypes = JsonSerializer.Deserialize<List<ProductType>>(ProductTypeData);

                if (ProductTypes is not null && ProductTypes.Any())
                {
                    context.ProductTypes.AddRange(ProductTypes);
                }
            }

            if (!context.Products.Any())
            {
                var ProductsData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerce.Persistence\Data\products.json");
                var Products = JsonSerializer.Deserialize<List<Product>>(ProductsData);

                if (Products is not null && Products.Any())
                {
                    context.Products.AddRange(Products);
                }
            }

            context.SaveChanges();
        }

        public async Task IdentityIntializeAsync()
        {
            try 
            {
                if (!roleManager.Roles.Any())
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));

                }
                if (!userManager.Users.Any())
                {
                    var user1 = new ApplicationUser()
                    {
                        Email = "mariam@gmail.com",
                        DisplayName = "mariam khafagy",
                        PhoneNumber = "01000130621",
                        UserName = "mariam"

                    };
                    var user2 = new ApplicationUser()
                    {
                        Email = "moana@gmail.com",
                        DisplayName = "moana khafagy",
                        PhoneNumber = "01000130621",
                        UserName = "moana"

                    };
                    await userManager.CreateAsync(user1,"P@sswOrd");
                    await userManager.CreateAsync(user2, "P@sswOrd");

                    await userManager.AddToRoleAsync(user1, "Admin");
                    await userManager.AddToRoleAsync(user2, "SuperAdmin");


                }
                await identityDbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
