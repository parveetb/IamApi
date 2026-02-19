using System.Diagnostics.CodeAnalysis;
using IAM.Api.Configuration;
using IAM.Application.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace IAM.Api.Middleware.ServiceRegistrations
{
    [ExcludeFromCodeCoverage]
    internal class RegisterHealthChecks : IServiceRegistration
    {
        public void RegisterServices(IServiceCollection services, IConfigurationRoot configuration)
        {
            IHealthChecksBuilder healthChecksBuilder = services.AddHealthChecks();

            var healthCheckConfiguration = configuration.GetSection(nameof(UriHealthCheckConfiguration)).Get<UriHealthCheckConfiguration>();

            if (healthCheckConfiguration is not null && healthCheckConfiguration.UriEndPoints is not null)
            {
                foreach (UriHealthCheckEndPoint endpoint in healthCheckConfiguration.UriEndPoints)
                {
                    if (endpoint.Uri is not null)
                    {
                        healthChecksBuilder.AddUrlGroup(endpoint.Uri, endpoint.Name, HealthStatus.Unhealthy);
                    }
                }
            }

            services
                .AddHealthChecksUI()
                .AddInMemoryStorage();
        }
    }
}