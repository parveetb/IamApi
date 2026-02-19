using System.Diagnostics.CodeAnalysis;
using System.Net;
using IAM.Application.Exceptions;
using Microsoft.OData;

namespace IAM.Api.Middleware.ErrorHandling
{
    /// <summary>
    /// Capture unexpected oData Exceptions within middleware and format them as an ODataError object.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly bool _isProduction;

        /// <summary>
        /// Capture unexpected oData Exceptions and format them as an ODataError object.
        /// </summary>
        /// <param name="next"></param>
        /// <param name="env"></param>
        public ErrorHandlingMiddleware(
            RequestDelegate next,
            IHostEnvironment env)
        {
            _next = next;
            _isProduction = env.IsProduction();
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
                if (context.Response.StatusCode == (int)HttpStatusCode.NotFound)
                {
                    throw new EndpointNotFoundException("Endpoint or entity not found.");
                }
            }
            catch (BadRequestException exception)
            {
                context = await GenerateODataErrorAsync(StatusCodes.Status400BadRequest, exception, context);
            }
            catch (EndpointNotFoundException exception)
            {
                context = await GenerateODataErrorAsync(StatusCodes.Status404NotFound, exception, context);
            }
            catch (NotFoundException exception)
            {
                context = await GenerateODataErrorAsync(StatusCodes.Status404NotFound, exception, context);
            }
            catch (Exception exception)
            {
                context = await GenerateODataErrorAsync(StatusCodes.Status500InternalServerError, exception, context);
            }
        }

        private async Task<HttpContext> GenerateODataErrorAsync(int statusCode, Exception exception, HttpContext context)
        {
            var dataError = new ODataError
            {
                Message = exception.Message,
                Target = context.Request.Path,
                Code = statusCode.ToString(),
            };

            if (!_isProduction)
            {
                dataError.InnerError = new ODataInnerError
                {
                    Properties =
                    {
                        ["Message"] = new ODataPrimitiveValue(exception.Message),
                        ["StackTrace"] = new ODataPrimitiveValue(exception.StackTrace),
                        //TODO: Add more properties to the InnerError object
                    }
                };
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(dataError.ToString());

            return context;
        }
    }
}
