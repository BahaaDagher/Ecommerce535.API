using Ecommerce535.API.JwtFeatures;
using Ecommerce535.API.Repositories;
using Ecommerce535.API.Utilities;
using Ecommerce535.API.Utilities.DbInitializer;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Ecommerce535.API
{
    public static class ApplicationConfiguration
    {
        public static void RegisterConfig( this IServiceCollection services)
        {
            services.AddScoped<IRepository<Models.Product>, Repository<Models.Product>>();
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Brand>, Repository<Brand>>();
            services.AddScoped<IRepository<Order>, Repository<Order>>();
            services.AddScoped<IRepository<OrderItem>, Repository<OrderItem>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IRepository<ApplicationUserOtp>, Repository<ApplicationUserOtp>>();
            services.AddScoped<IProductSubImageRepository, ProductSubImageRepository>();
            services.AddScoped<IProductColorRepository, ProductColorRepository>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IDbInitializer, DbInitializer>();
            services.AddScoped<IJwtHandler , JwtHandler>();
        }
    }
}
