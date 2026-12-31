using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.Interfaces.Repositories;
using CleanArchitectureDemo.Infrastructure.Implementations;
using CleanArchitectureDemo.Infrastructure.Implementations.Repositories;
using CleanArchitectureDemo.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureDemo.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IMemberRepository, MemberRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
