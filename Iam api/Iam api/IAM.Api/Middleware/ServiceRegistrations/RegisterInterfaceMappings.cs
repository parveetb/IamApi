using IAM.Api.Telemetry;
using IAM.Application;
using IAM.Application.Interfaces;
using IAM.Infrastructure;
using Microsoft.ApplicationInsights.Extensibility;
using System.Diagnostics.CodeAnalysis;

namespace IAM.Api.Middleware.ServiceRegistrations
{
    [ExcludeFromCodeCoverage]
    public class RegisterInterfaceMappings : IServiceRegistration
    {
        public void RegisterServices(IServiceCollection services, IConfigurationRoot configuration)
        {
            services
                .AddSingleton<ITelemetryInitializer, TelemetryInitializer>(_ => new TelemetryInitializer("IAM Api"))
                .RegisterCoreDependencies(configuration)
                .RegisterInfrastructureServices(configuration["ConnectionStrings:IAMDatabase"]);
        }
    }
}
