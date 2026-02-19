using System.Diagnostics.CodeAnalysis;
using IAM.Application.Interfaces;

namespace IAM.Api.Middleware.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ServiceRegistrationExtension
    {
        /// <summary>
        /// Adds the services in assembly.
        /// </summary>
        /// <param name="services">The services.</param>
        /// <param name="configuration">The configuration.</param>
        public static void AddServicesInAssembly(this IServiceCollection services, IConfigurationRoot configuration)
        {
            var appServices = typeof(Program).Assembly.DefinedTypes
                .Where(x => typeof(IServiceRegistration)
                    .IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
                .Select(Activator.CreateInstance)
                .Cast<IServiceRegistration>().ToList();

            appServices.ForEach(svc => svc.RegisterServices(services, configuration));
        }
    }
}
