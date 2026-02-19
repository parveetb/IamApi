using IAM.Api.Constants;
using IAM.Api.Middleware.ServiceRegistrations;
using IAM.Api.Models;
using IAM.Api.Models.SeedingData;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.Identity.Web.Resource;
using Microsoft.OData;

namespace IAM.Api.Controllers.v1._0
{
    [ApiController]
    [Authorize(AuthenticationSchemes = AuthScheme.ServerAuth)]
    [RequiredScopeOrAppPermission(AcceptedAppPermission = new[] { Scopes.SeedingReadWriteAll })]
    public class SeedDataController(ISeedDataService seedingDataService) : ODataController
    {
        [HttpPost(ODataRoutes.AddSeedDataUrl)]
        [ProducesResponseType<MemberDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ODataError>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ODataError>(StatusCodes.Status500InternalServerError)]
        [Produces("application/json", "application/xml")]
        public async Task<ActionResult> Post([FromBody] IEnumerable<AddMemberSeedDataViewModel> requests)
        {
            var membersToCreate = requests.Select(GetMemberToCreate);
            var result = await seedingDataService.BatchCreateMembersAsync(membersToCreate);

            return result.IsFailure
                ? ODataErrorResult(StatusCodes.Status500InternalServerError.ToString(), result.Error.Description)
                : Created(string.Empty, result.Value!.Select(member => new MemberCreatedModel { CustomerNumber = member.customerNumber, IdpObjectId = member.idpObjectId }).ToList());
        }

        [HttpPost(ODataRoutes.BatchDeleteSeedDataUrl)]
        [ProducesResponseType<MemberDto>(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> BatchDelete([FromBody] IEnumerable<int> customerNumbers)
        {
            await seedingDataService.BatchDeleteUsersAsync(customerNumbers);

            return NoContent();
        }

        private static MemberDto GetMemberToCreate(AddMemberSeedDataViewModel request) =>
            new()
            {
                CustomerNumber = request.CustomerNumber!.Value,
                FirstName = request.FirstName!,
                LastName = request.LastName!,
                DateOfBirth = request.DateOfBirth,
                NINumber = request.NINumber,
                Postcode = request.Postcode,
                User = new()
                {
                    Email = request.User!.Email!,
                    AuthenticationPhoneNumber = request.User!.AuthenticationPhoneNumber,
                    UserStatusTypeId = (int)request.User!.UserStatusTypeId!,
                }
            };
    }
}
