using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;
using DocumentAccessRequestManagmentSystem.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentAccessRequestManagmentSystem.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<IAccessRequestService, AccessRequestService>();
        services.AddScoped<IRequestDecisionService, RequestDecisionService>();
        return services;
    }
}
