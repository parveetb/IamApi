using IAM.Api.Constants;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Api.Models;
using IAM.Api.Models.Members;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using Microsoft.OData;
using Newtonsoft.Json;

namespace IAM.Api.Controllers.v1._0
{
    public class MemberController(IMemberService memberService, ILogger<MemberController> logger) : Controller
    {
        /// <summary>
        /// Returns member data
        /// </summary>
        /// <param name="customerNumber"></param>
        /// <response code="200">OK.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Not found.</response>
        /// <response code="500">Internal server error.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.MemberReadAll, Scopes.MemberReadWriteAll })]
        [ProducesResponseType<MemberDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.GetMemberUrl)]
        public async Task<ActionResult> Get([FromRoute] int customerNumber)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    logger.LogError($"BadRequest - customerNumber: {customerNumber}");

                    return BadRequest(ModelState);
                }

                var result = await memberService.GetMemberDetailsAsync(customerNumber);

                if (result is null)
                {
                    logger.LogError($"Member not found - customerNumber: {customerNumber}");

                    return NotFound();
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Returns member data using the B2C Object ID (IdpId).
        /// </summary>
        /// <param name="idpId"></param>
        /// <response code="200">OK.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Not found.</response>
        /// <response code="500">Internal server error.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.MemberReadAll, Scopes.MemberReadWriteAll })]
        [ProducesResponseType<MemberDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.GetMemberByIdpId)]
        public async Task<ActionResult> Get([FromRoute] Guid idpId)
        {

            try
            {
                var result = await memberService.GetMemberByIdpIdAsync(idpId);

                if (result.IsNotFound)
                {
                    return NotFound();
                }

                if (result.IsFailure)
                {
                    throw new Exception($"{result.Error.Code}: {result.Error.Description}");
                }

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Returns member data using the UniqueId and appName.
        /// </summary>
        /// <param name="uniqueId"></param>
        /// <param name="appName"></param>
        /// <response code="200">OK.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Not found.</response>
        /// <response code="500">Internal server error.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.MemberReadAll, Scopes.MemberReadWriteAll })]
        [ProducesResponseType<MemberDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpGet(ODataRoutes.GetMemberByUniqueId)]
        public async Task<ActionResult> Get([FromRoute] Guid? uniqueId, [FromRoute] string? appName)
        {

            if (string.IsNullOrEmpty(appName))
            {
                return BadRequest("appName is required");
            }

            if (!uniqueId.HasValue)
            {
                return BadRequest("UniqueId is required");
            }

            try
            {
                var result = await memberService.GetMemberByUniqueIdAsync(uniqueId.Value, appName);

                if (result.IsNotFound)
                {
                    return NotFound();
                }

                if (result.IsFailure)
                {
                    throw new Exception($"{result.Error.Code}: {result.Error.Description}");
                }

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Updates or creates member data
        /// </summary>
        /// <param name="request"></param>
        /// <response code="200">OK.</response>
        /// <response code="201">Created.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="409">Conflict.</response>
        /// <response code="500">Internal server error.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.MemberReadWriteAll })]
        [ProducesResponseType<MemberDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<MemberDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPut(ODataRoutes.UpsertMemberUrl)]
        public async Task<ActionResult> Put([FromBody] UpsertMemberViewModel request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    logger.LogError($"BadRequest - member: {JsonConvert.SerializeObject(request)}");

                    return BadRequest(ModelState);
                }

                var member = await memberService.GetMemberAsync(request.CustomerNumber!.Value);
                var update = GetMemberUpsert(request);

                if (member is not null)
                {
                    update.User.Id = member.User.Id;

                    await memberService.UpdateMemberAsync(update);

                    return Ok(new MemberCreatedModel
                    { CustomerNumber = update.CustomerNumber, IdpObjectId = update.User.IdpObjectId });
                }

                await memberService.CreateMemberAsync(update);

                return Created(string.Empty,
                    new MemberCreatedModel { CustomerNumber = update.CustomerNumber, IdpObjectId = update.User.IdpObjectId });
            }
            catch (Exception ex)
            {
                if (ex.InnerException is not null)
                {
                    var column = ex.InnerException.Message.Contains("NINumber") ? "NINumer" :
                        ex.InnerException.Message.Contains("IdpObjectId") ? "IdpObjectId" :
                        ex.InnerException.Message.Contains("CustomerNumber") ? "CustomerNumber" :
                        ex.InnerException.Message.Contains("Email") ? "Email" : string.Empty;

                    if (column.Length > 0)
                    {
                        logger.LogError($"Conflict on {column} - {JsonConvert.SerializeObject(request)}");

                        return Conflict(column);
                    }
                }

                logger.LogError(ex, ex.Message);

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Creates member data.
        /// </summary>
        /// <param name="request"></param>
        /// <response code="200">OK.</response>
        /// <response code="201">Created.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="409">Conflict.</response>
        /// <response code="500">Internal server error.</response>
        [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
        [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.MemberReadWriteAll })]
        [ProducesResponseType<MemberDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<MemberDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ODataError>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        [HttpPost(ODataRoutes.UpsertMemberUrl)]
        public async Task<ActionResult> Post([FromBody] B2cUserViewModel request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    logger.LogError($"BadRequest - member: {JsonConvert.SerializeObject(request)}");

                    return BadRequest(ModelState);
                }

                var result = await memberService.

                var member = await memberService.GetMemberAsync(request.CustomerNumber!.Value);
                var update = GetMemberUpsert(request);

                if (member is not null)
                {
                    update.User.Id = member.User.Id;

                    await memberService.UpdateMemberAsync(update);

                    return Ok(new MemberCreatedModel
                    { CustomerNumber = update.CustomerNumber, IdpObjectId = update.User.IdpObjectId });
                }

                await memberService.CreateMemberAsync(update);

                return Created(string.Empty,
                    new MemberCreatedModel { CustomerNumber = update.CustomerNumber, IdpObjectId = update.User.IdpObjectId });
            }
            catch (Exception ex)
            {
                if (ex.InnerException is not null)
                {
                    var column = ex.InnerException.Message.Contains("NINumber") ? "NINumer" :
                        ex.InnerException.Message.Contains("IdpObjectId") ? "IdpObjectId" :
                        ex.InnerException.Message.Contains("CustomerNumber") ? "CustomerNumber" :
                        ex.InnerException.Message.Contains("Email") ? "Email" : string.Empty;

                    if (column.Length > 0)
                    {
                        logger.LogError($"Conflict on {column} - {JsonConvert.SerializeObject(request)}");

                        return Conflict(column);
                    }
                }

                logger.LogError(ex, ex.Message);

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private static MemberDto GetMemberUpsert(UpsertMemberViewModel request)
        {
            var userRequest = request.User;

            return new()
            {
                CustomerNumber = request.CustomerNumber!.Value,
                FirstName = request.FirstName!,
                LastName = request.LastName!,
                DateOfBirth = request.DateOfBirth,
                NINumber = request.NINumber,
                Postcode = request.Postcode,
                User = new()
                {
                    IdpObjectId = userRequest!.IdpObjectId!.Value,
                    Email = userRequest!.Email!,
                    AuthenticationPhoneNumber = userRequest.AuthenticationPhoneNumber,
                    UserStatusTypeId = (int)userRequest.UserStatusTypeId!,
                }
            };
        }
    }
}
