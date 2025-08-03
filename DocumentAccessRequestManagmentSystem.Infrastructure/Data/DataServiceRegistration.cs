using DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data;

internal static class DataServiceRegistration
{
    internal static IServiceCollection AddDataInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("AppDB"));

        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
