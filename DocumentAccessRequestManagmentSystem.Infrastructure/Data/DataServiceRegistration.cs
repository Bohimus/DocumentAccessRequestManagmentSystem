using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;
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
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("AppDB"), ServiceLifetime.Singleton);

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IAccessRequestRepository, AccessRequestRepository>();
        services.AddScoped<IRequestDecisionRepository, RequestDecisionRepository>();

        return services;
    }
}
