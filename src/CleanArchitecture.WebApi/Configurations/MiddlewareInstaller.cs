using CleanArchitecture.WebApi.Middleware;

namespace CleanArchitecture.WebApi.Configurations;

public sealed class MiddlewareInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<ExceptionMiddleware>();
    }
}
