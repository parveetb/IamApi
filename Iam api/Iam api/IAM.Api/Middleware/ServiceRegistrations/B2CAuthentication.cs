using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Logging;
using AuthenticationFailedContext = Microsoft.AspNetCore.Authentication.JwtBearer.AuthenticationFailedContext;
using MessageReceivedContext = Microsoft.AspNetCore.Authentication.JwtBearer.MessageReceivedContext;
using TokenValidatedContext = Microsoft.AspNetCore.Authentication.JwtBearer.TokenValidatedContext;

namespace IAM.Api.Middleware.ServiceRegistrations
{
    internal static class AuthScheme
    {
        internal const string UserAuth = "B2CBearer";
        internal const string ServerAuth = "AADBearer";
    }

    internal static class B2CAuthentication
    {
        private static Func<ForbiddenContext, Task>? existingOnForbiddenHandler;
        private static Func<MessageReceivedContext, Task>? existingOnMessageReceivedHandler;
        private static Func<AuthenticationFailedContext, Task>? existingOnAuthenticationFailedHandler;
        private static Func<TokenValidatedContext, Task>? existingOnTokenValidatedHandler;

        internal static IHostApplicationBuilder AddB2CApiAuthentication(this IHostApplicationBuilder builder)
        {
            IdentityModelEventSource.ShowPII = builder.Environment.IsDevelopment();
            IdentityModelEventSource.LogCompleteSecurityArtifact = builder.Environment.IsDevelopment();
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(builder.Configuration, "AzureAdB2C", AuthScheme.UserAuth);

            builder.Services.AddAuthentication()
                .AddMicrosoftIdentityWebApi(builder.Configuration, "AzureAd", AuthScheme.ServerAuth);

            builder.Services.Configure<JwtBearerOptions>(AuthScheme.UserAuth, options =>
                {
                    existingOnTokenValidatedHandler = options.Events.OnTokenValidated;
                    options.Events.OnTokenValidated = OnTokenValidatedAsync;

                    existingOnAuthenticationFailedHandler = options.Events.OnAuthenticationFailed;
                    options.Events.OnAuthenticationFailed = OnAuthenticationFailedAsync;

                    existingOnMessageReceivedHandler = options.Events.OnMessageReceived;
                    options.Events.OnMessageReceived = OnMessageReceivedAsync;

                    existingOnForbiddenHandler = options.Events.OnForbidden;
                    options.Events.OnForbidden = OnForbiddenAsync;
                });
            builder.Services.AddAuthorization();
            return builder;
        }

        private static async Task OnForbiddenAsync(ForbiddenContext context)
        {
            await existingOnForbiddenHandler(context);
            await Task.FromResult(0);
        }

        private static async Task OnMessageReceivedAsync(MessageReceivedContext context)
        {
            await existingOnMessageReceivedHandler(context);
            await Task.FromResult(0);
        }

        private static async Task OnTokenValidatedAsync(TokenValidatedContext context)
        {
            await existingOnTokenValidatedHandler(context);
            await Task.FromResult(0);
        }

        private static async Task OnAuthenticationFailedAsync(AuthenticationFailedContext context)
        {
            await existingOnAuthenticationFailedHandler(context);
            await Task.FromResult(0);
        }
    }
}
