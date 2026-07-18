using CleanArchitecture.Application.Abstractions;
using CleanArchitecture.Application.Services;
using CleanArcihtecture.Infrastructure.Authenticaton;
using CleanArcihtecture.Infrastructure.Services;

namespace CleanArchitecture.WebApi.Configurations;

public sealed class InfrastructureInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IMailService, MailService>();
    }
}
