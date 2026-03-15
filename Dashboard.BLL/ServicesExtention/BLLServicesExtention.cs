using Dashboard.BLL;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Dashboard.BLL
{
    public static class BLLServicesExtention
    {
        public static void AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<IProductManager, ProductManager>();
            services.AddScoped<IImageManager, ImageManager>();
            services.AddValidatorsFromAssembly(typeof(BLLServicesExtention).Assembly);
            // services.AddAutoMapper(typeof(BLLServicesExtention).Assembly);
            services.AddScoped<IErrorMapper, ErrorMapper>();
        }
    }
}
