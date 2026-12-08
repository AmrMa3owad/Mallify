using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Store.Application.Auth;
using Store.Application.Categories;
using Store.Application.Dashboard;
using Store.Application.Orders;
using Store.Application.Products;

namespace Store.Application;

public static class DependencyInjection
{
    /// <summary>Registers the use-case services. Infrastructure supplies the abstractions they depend on.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
