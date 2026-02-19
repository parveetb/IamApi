using System.Diagnostics.CodeAnalysis;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Infrastructure.Repositories;
using IAM.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IAM.Infrastructure
{
    [ExcludeFromCodeCoverage]
    public static class DependencyConfiguration
    {
        public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services, string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception("Unable to find IAM database connection string");
            }

            services.AddDbContext<IamDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IApplicationRepository, ApplicationRepository>();
            services.AddScoped<IMemberRepository, MemberRepository>();
            services.AddScoped<IUserApplicationConsentRepository, UserApplicationConsentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUniqueIdentifierRepository, UniqueIdentifierRepository>();
            services.AddScoped<IMemberApiService, MemberApiService>();
            services.AddScoped<IConsentVersionRepository, ConsentVersionRepository>();

            return services;
        }
    }
}
