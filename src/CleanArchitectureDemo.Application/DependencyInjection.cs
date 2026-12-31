using CleanArchitectureDemo.Application.Interfaces.Services;
using CleanArchitectureDemo.Application.Implementations.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureDemo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IMemberService, MemberService>();

        return services;
    }
}