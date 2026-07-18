namespace CleanArchitecture.WebApi.Configurations;

public sealed class SwaggerInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
    }
}
