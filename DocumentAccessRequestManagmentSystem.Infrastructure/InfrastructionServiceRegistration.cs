using DocumentAccessRequestManagmentSystem.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentAccessRequestManagmentSystem.Infrastructure;

public static class InfrastructionServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataInfrastructure(configuration);
        return services;
    }
}
