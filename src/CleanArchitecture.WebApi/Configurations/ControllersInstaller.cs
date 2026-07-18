namespace CleanArchitecture.WebApi.Configurations;

public sealed class ControllersInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
    }
}
