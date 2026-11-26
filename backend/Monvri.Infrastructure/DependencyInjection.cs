using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Monvri.Infrastructure.Persistence;

namespace Monvri.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<MonvriDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}