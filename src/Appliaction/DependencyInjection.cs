using System.Reflection;
using Application.Interfaces;
using Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Later, when you have services:
        // services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IUserService, UserService>();
        // services.AddAutoMapper(assembly); // when profiles exist

        return services;
    }
}
