using System.Reflection;
using IAM.Application.Interfaces;
using IAM.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IAM.Application.Extensions
{
    public static class ProvisioningServiceExtensions
    {
        public static IHostApplicationBuilder AddProvisioningService(this IHostApplicationBuilder builder)
        {
            var appServices = Assembly.GetExecutingAssembly().DefinedTypes
                .Where(x => typeof(IProvisioningService)
                    .IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
                .Select(Activator.CreateInstance)
                .Cast<IProvisioningService>().ToList();

            appServices.ForEach(svc => svc.Register(builder));

            builder.Services.AddScoped<IProvisioningServiceFactory, ProvisioningServiceFactory>();

            return builder;
        }


    }
}
