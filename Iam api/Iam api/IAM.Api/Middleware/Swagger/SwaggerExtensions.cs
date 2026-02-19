using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using IAM.Application.Interfaces;
using Microsoft.OpenApi.Models;

namespace IAM.Api.Middleware.Swagger
{
    public static class SwaggerExtensions
    {
        public static IHostApplicationBuilder AddVersionedSwagger(this IHostApplicationBuilder builder)
        {
            builder.Services
                .AddApiVersioning(options =>
                {
                    options.DefaultApiVersion = new ApiVersion(1, 0);
                    options.ReportApiVersions = true;
                    options.AssumeDefaultVersionWhenUnspecified = true;
                    options.ApiVersionReader = new HeaderApiVersionReader("api-version");
                });

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "IAM API",
                    Description = "API to manage identities and third party integration.",
                });

                foreach (var xmlPath in GetAllXmlFilePaths())
                {
                    options.IncludeXmlComments(xmlPath);
                }

                options.DocumentFilter<AuthDocumentFilter>();
                options.DocumentFilter<UnusedComponentSchemaCleaner>();
                options.OperationFilter<AuthResponsesOperationFilter>();

            });
            return builder;
        }

        public static IApplicationBuilder UseVersionedSwagger(this IApplicationBuilder app)
        {
            app.UseSwagger()
            .UseSwaggerUI(setup =>
            {
                setup.SwaggerEndpoint("swagger/v1/swagger.json", "IAM API: V1");
                setup.SwaggerEndpoint("swagger/v1/swagger.yaml", "IAM API: V1");
                setup.RoutePrefix = string.Empty;
            });

            return app;
        }


        private static List<string> GetAllXmlFilePaths()
        {
            var xmlPaths = new List<string>();

            foreach (var assemblyName in GetAssemblyNames("IAM"))
            {
                string path = Path.Combine(AppContext.BaseDirectory, $"{assemblyName}.xml");

                if (File.Exists(path))
                {
                    xmlPaths.Add(path);
                }
            }

            return xmlPaths;
        }

        private static List<string> GetAssemblyNames(string prefix)
        {
#pragma warning disable CS8619 // Nullability is handled in where clause
            return AppDomain
                .CurrentDomain
                .GetAssemblies()
                .Select(assmebly => assmebly.GetName().Name)
                .Where(name => !string.IsNullOrWhiteSpace(name) && name.StartsWith(prefix))
                .ToList();
#pragma warning restore CS8619
        }
    }
}