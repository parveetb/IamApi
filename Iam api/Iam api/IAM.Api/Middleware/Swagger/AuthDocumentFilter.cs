using IAM.Api.Middleware.ServiceRegistrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace IAM.Api.Middleware.Swagger
{
    public class AuthDocumentFilter(IHttpContextAccessor httpContextAccessor) : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {

            // Fetch param from query string.
            var query = httpContextAccessor?.HttpContext?.Request.Query;
            bool externalOnly = query is not null && query["externalOnly"] == "true";

            // if externalOnly param is false or empty we show all api's else we need to filter by authMethod 
            if (!externalOnly)
            {
                return;
            }

            // we remove all api's that are not for external users
            foreach (var item in context.ApiDescriptions)
            {
                var notUserScheme = item.CustomAttributes()
                    .OfType<AuthorizeAttribute>()
                    .Any(a => a.AuthenticationSchemes != AuthScheme.UserAuth);

                if (notUserScheme)
                {
                    swaggerDoc.Paths.Remove("/" + item.RelativePath);
                }
            }
        }
    }

}
