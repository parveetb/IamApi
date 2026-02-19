using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace IAM.Api.Middleware.Swagger
{
    public class AuthResponsesOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (context != default && context.MethodInfo != default && context.MethodInfo.DeclaringType != default)
            {
                IEnumerable<AuthorizeAttribute> authAttributes = context.MethodInfo.DeclaringType.GetCustomAttributes(true)
                    .Union(context.MethodInfo.GetCustomAttributes(true))
                    .OfType<AuthorizeAttribute>();

                if (authAttributes.Any() && !operation.Responses.Any(r => r.Key == "401"))
                    operation.Responses.Add("401", new OpenApiResponse { Description = "User not authenticated." });

                 if (authAttributes.Any() && !operation.Responses.Any(r => r.Key == "403"))
                     operation.Responses.Add("403", new OpenApiResponse { Description = "User not authorized to access this endpoint." });
            }
        }
    }
}

