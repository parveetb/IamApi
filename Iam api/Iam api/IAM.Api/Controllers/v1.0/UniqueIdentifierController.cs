using IAM.Api.Constants;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Api.Models;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.Identity.Web.Resource;
using Microsoft.OData;

namespace IAM.Api.Controllers.v1._0
{
    public class UniqueIdentifierController(IUniqueIdentifierService uniqueIdentifierService, ILogger<UniqueIdentifierController> logger)
        : ODataController
    {
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.UniqueIdRead })]
        [ProducesResponseType<UniqueIdModel>(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [HttpGet(ODataRoutes.GetUniqueIdentifierUrl)]
        public async Task<ActionResult<dynamic>> Get(int customerNumber, string applicationExternalId)
        {
            var uniqueId = await uniqueIdentifierService.GetUniqueId(customerNumber, applicationExternalId);

            if (uniqueId is null)
            {
                return NotFound();
            }

            return Ok(new UniqueIdModel { UniqueId = uniqueId.ToString() });
        }

        /// <summary>
        /// Server to Server Call - Add unique identifier for a combination set of an application and a user into IAM.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="customerNumber"></param>
        /// <response code="201">Created.</response>
        /// <response code="204">No Content.</response>
        /// <response code="400">Bad Request.</response>
        /// <response code="404">Not Found.</response>
        /// <response code="500">Internal server failure.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.UniqueIdWrite })]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPut(ODataRoutes.SetUniqueIdentifierUrl)]
        public async Task<ActionResult> Put(int customerNumber, [FromBody] AddUniqueIdViewModel model)
        {
            try
            {
                var deleted = await uniqueIdentifierService.UpsertAsync(customerNumber, model.ApplicationName, model.UniqueId);

                if (deleted)
                {
                    return NoContent();
                }

                return Created(string.Empty, null);
            }
            catch (ApplicationNotFoundException ex)
            {
                logger.LogError(ex, $"The application: {model.ApplicationName}, was not found.");

                return NotFound();
            }
            catch (MemberNotFoundException ex)
            {
                logger.LogError(ex, $"The member with the customer number: {customerNumber}, was not found.");

                return NotFound();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
