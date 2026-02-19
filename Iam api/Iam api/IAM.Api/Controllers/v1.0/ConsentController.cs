using IAM.Api.Constants;
using IAM.Api.Middleware.Extensions;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Api.Models;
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
    public class ConsentController(IConsentService consentService, ILogger<ConsentController> logger) : ODataController
    {
        [Authorize(AuthenticationSchemes = AuthScheme.UserAuth)]
        [RequiredScopeOrAppPermission(AcceptedScope = new[] { Scopes.ConsentReadWrite })]
        [ProducesResponseType<ConsentDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.GetConsentUrl)]
        public async Task<ActionResult> Get([FromRoute] string applicationName)
        {
            try
            {
                var consent = await consentService.GetConsentAsync(User.GetCustomerNumber(), applicationName);

                return Ok(consent);
            }
            catch (ApplicationNotFoundException ex)
            {
                logger.LogError(ex, $"The application: {applicationName}, was not found.");

                return NotFound();
            }
            catch (ConsentVersionNotFoundException ex)
            {
                logger.LogError(ex, $"Consent version for the application: {applicationName}, was not found.");

                return NotFound();
            }
            catch (MemberNotFoundException ex)
            {
                logger.LogError(ex, $"The member with the customer number: {User.GetCustomerNumber()}, was not found.");

                return Ok(new ConsentDto { IsConsented = false });

                // Do not return NotFound because in the initial implementation
                // the member is expected to be missing from the IAM database.
                // SaveConsent will add the member to the database.
            }
        }

        /// <summary>
        /// Returns consent value for members of an application.
        /// </summary>
        /// /// <param name="customerNumber"></param>
        /// /// <param name="applicationName"></param>
        /// <response code="200">OK.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="404">Not found.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.ConsentReadWriteAll, Scopes.ConsentReadAll })]
        [ProducesResponseType<ConsentDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.GetConsentServerAuthUrl)]
        public async Task<ActionResult> Get([FromRoute] string applicationName, int customerNumber)
        {
            try
            {
                var result = await consentService.GetConsentAndUniqueIdAsync(customerNumber, applicationName);

                return Ok(result);
            }
            catch (ApplicationNotFoundException ex)
            {
                logger.LogError(ex, $"The application: {applicationName}, was not found.");

                return NotFound();
            }
            catch (ConsentVersionNotFoundException ex)
            {
                logger.LogError(ex, $"Consent version for the application: {applicationName}, was not found.");

                return NotFound();
            }
            catch (MemberNotFoundException ex)
            {
                logger.LogError(ex, $"The member with the customer number: {customerNumber}, was not found.");

                return NotFound();
            }
        }

        /// <summary>
        /// Add consent for applications into IAM and looks to provision or update the 3rd party account if neccessary.
        /// </summary>
        /// <param name="applicationName"></param>
        /// <response code="201">Created.</response>
        /// <response code="400">Bad Request.</response>
        /// <response code="500">Internal server failure.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.UserAuth)]
        [RequiredScopeOrAppPermission(AcceptedScope = new[] { Scopes.ConsentReadWrite })]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPost(ODataRoutes.SetConsentUrl)]
        public async Task<ActionResult> Post([FromRoute] string applicationName)
        {
            try
            {
                await consentService.AddConsentAsync(User.GetCustomerNumber(), applicationName, true);
            }
            catch (ApplicationNotFoundException)
            {
                return NotFound();
            }

            return Created(string.Empty, null);
        }

        /// <summary>
        /// Server to Server Call - Add consent for applications into IAM and looks to provision or update the 3rd party account if neccessary.
        /// </summary>
        /// <param name="model"></param>
        /// <response code="201">Created.</response>
        /// <response code="400">Bad Request.</response>
        /// <response code="500">Internal server failure.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.ConsentReadWriteAll })]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPost(ODataRoutes.AddConsentUrl)]
        public async Task<ActionResult> Post([FromBody] AddConsentViewModel model)
        {
            try
            {
                await consentService.AddConsentAsync(model.CustomerNumber, model.ApplicationName, model.ProvisionUser);
            }
            catch (ApplicationNotFoundException)
            {
                return NotFound("Application not found");
            }
            catch (NotFoundException)
            {
                return NotFound("User not found");
            }

            return Created(string.Empty, null);
        }

    }
}
