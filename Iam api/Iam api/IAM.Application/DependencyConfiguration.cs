using Azure.Identity;
using IAM.Application.Configuration;
using IAM.Application.Constants;
using IAM.Application.Interfaces.Services;
using IAM.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;
using System.Diagnostics.CodeAnalysis;

namespace IAM.Application
{
    [ExcludeFromCodeCoverage]
    public static class DependencyConfiguration
    {
        public static IServiceCollection RegisterCoreDependencies(this IServiceCollection services, IConfigurationRoot configuration)
        {
            services.AddScoped<IApplicationService, ApplicationService>();
            services.AddScoped<IConsentService, ConsentService>();
            services.AddScoped<IIdentityProviderService, IdentityProviderService>();
            services.AddScoped<IUniqueIdentifierService, UniqueIdentifierService>();
            services.AddScoped<IMemberService, MemberService>();
            services.AddScoped<ISeedDataService, SeedDataService>();
            services.AddScoped<IConsentVersionService, ConsentVersionService>();

            services.AddGraphClient(configuration);

            return services;
        }

        private static IServiceCollection AddGraphClient(this IServiceCollection services, IConfigurationRoot configuration)
        {
            var azureAdConfig = configuration.GetSection(AzureAdB2CConstants.AzureAd)
                ?? throw new InvalidOperationException($"The configuration for {AzureAdB2CConstants.AzureAd} was not found.");

            services.Configure<AzureAdOptions>(azureAdConfig);

            var tenantId = azureAdConfig.GetSection(AzureAdB2CConstants.TenantId).Value;
            var clientId = azureAdConfig.GetSection(AzureAdB2CConstants.ClientId).Value;
            var clientSecret = azureAdConfig.GetSection(AzureAdB2CConstants.ClientSecret).Value;

            services.AddSingleton(new GraphServiceClient(new ClientSecretCredential(tenantId, clientId, clientSecret)));

            return services;
        }
    }
}
