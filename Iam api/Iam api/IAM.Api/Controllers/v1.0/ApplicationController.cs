using IAM.Api.Constants;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.Identity.Web.Resource;
using Microsoft.OData;

namespace IAM.Api.Controllers.v1._0
{
    [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
    [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.ApplicationManagement })]
    public class ApplicationController(IApplicationService applicationService, IConsentVersionService consentVersionService,
        ILogger<ApplicationController> logger) : ODataController
    {
        [ProducesResponseType<List<ApplicationDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.ApplicationUrl)]
        public async Task<ActionResult> Get()
        {
            var result = await applicationService.GetAllAsync();

            if (result.IsFailure)
            {
                logger.LogError("An error occurred while retrieving applications.");

                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving applications.");
            }

            return Ok(result.Value);
        }

        [ProducesResponseType<ApplicationDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.GetApplicationUrl)]
        public async Task<ActionResult> Get(string applicationName)
        {
            var result = await applicationService.GetByNameAsync(applicationName);

            if (result.IsNotFound)
            {
                logger.LogError($"Application: {applicationName}, was not found.");

                return NotFound();
            }

            return Ok(result.Value);
        }

        /// <summary>
        /// Add integration application into IAM, required before adding user consent for applications.
        /// </summary>
        /// <param name="application"></param>
        /// <response code="201">Created.</response>
        /// <response code="500">Internal server failure.</response>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType<ODataError>(StatusCodes.Status409Conflict)]
        [Produces("application/json", "application/xml")]
        [HttpPost(ODataRoutes.ApplicationUrl)]
        public async Task<ActionResult> Post([FromBody] CreateApplicationDto application)
        {
            try
            {
                var result = await applicationService.CreateApplicationAsync(application);

                return Created(string.Empty, null);
            }
            catch (ApplicationExistsException)
            {
                logger.LogError($"Application: {application}, already exists.");

                return Conflict();
            }
        }

        /// <summary>
        /// Allows the consent version for an application to be updated.
        /// </summary>
        /// <param name="consentVersion"></param>
        /// <param name="applicationName"></param>
        /// <response code="201">Created.</response>
        /// <response code="204">No content.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Not found.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPost(ODataRoutes.SetConsentVersionUrl)]
        public async Task<ActionResult> Post([FromBody] ConsentVersionDto consentVersion, [FromRoute] string applicationName)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    logger.LogError($"BadRequest - ConsentVersionDto: {consentVersion}, applicationName: {applicationName}");

                    return BadRequest(ModelState);
                }

                var consentVersionDto =
                    await consentVersionService.GetByApplicationVersionAsync(applicationName, consentVersion.Version);

                if (consentVersionDto.IsNotFound)
                {
                    await consentVersionService.CreateConsentVersionAsync(consentVersion, applicationName);

                    logger.LogInformation($"The consent version for {applicationName} has been updated to {consentVersion.Version}");

                    return Created(string.Empty, null);
                }

                consentVersionDto!.Value!.ActivationDate = consentVersion.ActivationDate;

                await consentVersionService.UpdateConsentVersionAsync(consentVersionDto.Value);

                logger.LogInformation(
                    $"The activation date for the consent version {consentVersion.Version} for {applicationName} has been updated to {consentVersion.ActivationDate}");

                return NoContent();
            }
            catch (ApplicationNotFoundException ex)
            {
                logger.LogError(ex, $"The Application: {applicationName}, does not exist.");

                return NotFound();
            }
        }
    }
}
