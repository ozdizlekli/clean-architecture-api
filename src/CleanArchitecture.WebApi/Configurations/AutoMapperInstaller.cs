using CleanArchitecture.Persistence.Mappings;

namespace CleanArchitecture.WebApi.Configurations;

public sealed class AutoMapperInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
    }
}
