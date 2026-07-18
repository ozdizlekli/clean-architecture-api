using CleanArchitecture.Application.Services;
using FluentValidation;

namespace CleanArchitecture.WebApi.Configurations;

public sealed class FluentValidationInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssembly(typeof(ICarService).Assembly);
    }
}
