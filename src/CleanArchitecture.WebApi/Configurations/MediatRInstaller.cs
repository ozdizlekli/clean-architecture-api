using CleanArchitecture.Application.Services;

namespace CleanArchitecture.WebApi.Configurations;

public sealed class MediatRInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ICarService).Assembly));
    }
}
