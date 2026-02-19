using IAM.Api.Constants;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Application.Models;
using IAM.Common.Interfaces;
using IAM.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using Microsoft.OData;

namespace IAM.Api.Controllers.v1._0
{
    [RequiredScopeOrAppPermission(AcceptedScope = new[] { Scopes.AppToWebCreate })]
    public class AppToWebController(ILogger<AppToWebController> logger, IAppToWebService appToWebService) : Controller
    {

        /// <summary>
        /// Add a new app to web request for users using a mobile app.
        /// </summary>
        /// <param name="applicationName"></param>
        /// <response code="201">Created.</response>
        /// <response code="400">Bad Request.</response>
        /// <response code="500">Internal server failure.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.UserAuth)]
        [ProducesResponseType<AppToWebResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPost(ODataRoutes.AddAppToWebRequest)]
        public async Task<ActionResult> Post([FromBody]CreateAppToWebDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            var response = await appToWebService.AddRequest(token, model.RedirectUri);

            if (response.IsFailure)
            {
                logger.LogError("Failed to create app to web request: {Error}", response.Error);
                return BadRequest(response.Error);
            }

            return new OkObjectResult(response.Value);
        }
    }
}
