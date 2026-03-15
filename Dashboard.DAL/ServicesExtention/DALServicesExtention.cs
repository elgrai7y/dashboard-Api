using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dashboard.DAL
{
    public static class DALServicesExtention
    {
        public static void AddDALServices(this IServiceCollection services, IConfiguration configuration)
        {
            /*------------------------------------------------------------------*/
            var connectionString = configuration.GetConnectionString("ApiLab02Db");
            services.AddDbContext<AppDbContext>(options =>
            {
                options
                .UseSqlServer(connectionString)
                .UseAsyncSeeding(async (context, _, _) =>
                {
                    if (await context.Set<Product>().AnyAsync())
                    {
                        return;
                    }

                    if (await context.Set<Category>().AnyAsync())
                    {
                        return;
                    }

                    var products = SeedDataProvider.GetProducts();
                    var categories = SeedDataProvider.GetCategories();

                    await context.AddRangeAsync(products);
                    await context.AddRangeAsync(categories);

                    await context.SaveChangesAsync();
                })
                .UseSeeding((context, _) =>
                {
                    if (context.Set<Product>().Any())
                    {
                        return;
                    }

                    if (context.Set<Category>().Any())
                    {
                        return;
                    }

                    var products = SeedDataProvider.GetProducts();
                    var categories = SeedDataProvider.GetCategories();

                     context.AddRange(products);
                     context.AddRange(categories);

                     context.SaveChanges();
                });
            });
            /*------------------------------------------------------------------*/
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            /*------------------------------------------------------------------*/
        }
    }
}
