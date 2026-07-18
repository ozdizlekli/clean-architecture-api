using System.Reflection;
using Microsoft.Extensions.Hosting;

namespace CleanArchitecture.WebApi.Configurations;

public static class ServiceInstallerExtensions
{
    public static IServiceCollection InstallServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostBuilder hostBuilder,
        params Assembly[] assemblies)
    {
        IEnumerable<IServiceInstaller> installers = assemblies
            .SelectMany(assembly => assembly.DefinedTypes)
            .Where(type => typeof(IServiceInstaller).IsAssignableFrom(type)
                            && !type.IsInterface
                            && !type.IsAbstract)
            .Select(Activator.CreateInstance)
            .Cast<IServiceInstaller>();

        foreach (IServiceInstaller installer in installers)
        {
            installer.Install(services, configuration);
        }

        return services;
    }
}
