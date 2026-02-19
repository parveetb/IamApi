using Asp.Versioning;
using Azure.Identity;
using HealthChecks.UI.Client;
using IAM.Api.Configuration;
using IAM.Api.Middleware.ErrorHandling;
using IAM.Api.Middleware.Extensions;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Api.Middleware.Swagger;
using IAM.Application.Constants;
using IAM.Application.Extensions;
using IAM.Common.Extensions;
using IAM.Infrastructure.Extensions;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.OData;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Identity.Client;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;


public class Program
{
    [ExcludeFromCodeCoverage]
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var iamApiAppConfigurationUrl = string.Empty;

        if (!builder.Environment.IsDevelopment())
        {
            iamApiAppConfigurationUrl = builder.Configuration["IAMApiAppConfigurationUrl"];

            if (!string.IsNullOrWhiteSpace(iamApiAppConfigurationUrl))
            {
                builder.Configuration.AddAzureAppConfiguration(options =>
                {
                    options.Connect(new Uri(iamApiAppConfigurationUrl), new DefaultAzureCredential())
                        .ConfigureKeyVault(keyVault => { keyVault.SetCredential(new DefaultAzureCredential()); });
                });
                builder.Services.AddAzureAppConfiguration();
            }
        }

        builder.AddVersionedSwagger();


        builder.Services.AddSingleton<IConfidentialClientApplication>(serviceProvider =>
        {
            var config = builder.Configuration.GetSection("AzureAd");

            var tenantId = config.GetSection("TenantId").Value;
            var clientId = config.GetSection("ClientId").Value;
            var clientSecret = config.GetSection("ClientSecret").Value;
            var b2CPolicy = config.GetSection("B2CPolicy").Value;
            var authorityUrl = config.GetSection("Instance").Value;

            return ConfidentialClientApplicationBuilder.Create(clientId)
                .WithClientSecret(clientSecret)
                .WithTenantId(tenantId)
                .WithAuthority(new Uri($"{authorityUrl}/{tenantId}/{b2CPolicy}"))
                .Build();
        });

        builder.AddB2CApiAuthentication();

        builder.AddAppToWebService();

        builder.Services
            .AddEndpointsApiExplorer()
            .AddServicesInAssembly(builder.Configuration);

        var settingsSection = builder.Configuration.GetSection("DefaultConfigSettings");

        builder.Services
            .Configure<DefaultConfigSettings>(settingsSection)
            .AddApplicationInsightsTelemetry()
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });

        builder.AddProvisioningService();

        builder.Services.AddHttpClient(
            HttpClientConstants.Members,
            client =>
            {
                var membersApiKey = builder.Configuration["MembersApi:ApimKey"];
                var membersUrl = builder.Configuration["MembersApi:Url"];

                client.SetUpClient(membersApiKey, membersUrl);
            });

        var app = builder.Build();

        app
            .UseVersionedSwagger()
            .UseMiddleware<ErrorHandlingMiddleware>()
            .UseHttpsRedirection()
            .UseAuthentication()
            .UseRouting()
            .UseAuthorization();

        app.MapControllers();

        if (!string.IsNullOrEmpty(iamApiAppConfigurationUrl))
        {
            app.UseAzureAppConfiguration();
        }

        app.MapHealthChecks("/health", new HealthCheckOptions()
        {
            Predicate = _ => true,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            ResultStatusCodes =
            {
                [HealthStatus.Healthy] = StatusCodes.Status200OK,
                [HealthStatus.Degraded] = StatusCodes.Status500InternalServerError,
                [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
            },
            AllowCachingResponses = false
        });

        app.MapHealthChecksUI(setup =>
        {
            setup.AddCustomStylesheet(@"wwwroot\css\health-checks-ui.css");
            setup.UIPath = "/health-ui";
            setup.ApiPath = "/health-api";
        });

        if (app.Environment.IsDevelopment())
        {
            app.UseODataRouteDebug();
        }

        app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}