using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.IdentityProvider;
using IAM.Common.ResultPattern;
using IAM.Domain.Entities;

namespace IAM.Application.Services
{
    public class SeedDataService(IMemberRepository memberRepository, IUserRepository userRepository, IIdentityProviderService identityProviderService) : ISeedDataService
    {
        public async Task<Result<IEnumerable<(int customerNumber, Guid idpObjectId)>>> BatchCreateMembersAsync(IEnumerable<MemberDto> members)
        {
            List<(int customerNumber, Guid idpObjectId)> results = [];

            var idpUsers = members.Select(member => new CreateIdpUserDto(member.CustomerNumber, member.FirstName, member.LastName, member.User.Email, member.DateOfBirth, member.NINumber));
            var idpUsersCreated = await identityProviderService.BatchCreateUsersAsync(idpUsers);

            if (!idpUsersCreated.Any())
            {
                return new Error("GRAPH001", "Unable to create users in B2C.");
            }

            try
            {
                var accountStatus = await userRepository.GetAccountStatusAsync(1);

                var membersToCreate = GetMembersToCreate(members, idpUsersCreated, accountStatus);
                await memberRepository.BatchCreateAsync(membersToCreate);

                return membersToCreate.Select(member => (member.CustomerNumber, member.User.IdpObjectId)).ToList();
            }
            catch (Exception)
            {
                // Rollback
                await identityProviderService.BatchDeleteUsersAsync(idpUsersCreated.Values);

                throw;
            }
        }

        public async Task BatchDeleteUsersAsync(IEnumerable<int> customerNumbers)
        {
            var membersToDelete = await memberRepository.GetByCustomerNumbersAsync(customerNumbers);

            if (membersToDelete.Any())
            {
                var usersToDelete = membersToDelete.Select(member => member.User);

                await identityProviderService.BatchDeleteUsersAsync(usersToDelete.Select(user => user.IdpObjectId));
                await userRepository.BatchDeleteAsync(usersToDelete);
            }
        }

        private static List<Member> GetMembersToCreate(IEnumerable<MemberDto> members, IDictionary<int, Guid> idpUsersCreated, AccountStatusType accountStatus)
        {
            List<Member> results = [];

            foreach (var member in members)
            {
                if (idpUsersCreated.TryGetValue(member.CustomerNumber, out var idpUserId))
                {
                    var user = new User(idpUserId,member.CustomerNumber , member.User.Email, member.User.AuthenticationPhoneNumber, accountStatus);

                    var memberToCreate = new Member(member.CustomerNumber, member.FirstName, member.LastName,
                        member.DateOfBirth, member.NINumber, member.Postcode, user);

                    results.Add(memberToCreate);
                }
            }

            return results;
        }
    }
}
