using IAM.Application.Extensions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Common.ResultPattern;
using IAM.Domain.Entities;

namespace IAM.Application.Services
{
    public class MemberService(IMemberRepository memberRepository, IIdentityProviderService identityProviderService, IUserRepository userRepository) : IMemberService
    {
        public async Task<MemberDto> GetMemberAsync(long customerNumber)
        {
            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member is not null)
            {
                return member.ToMemberDto();
            }

            return null;
        }

        public async Task<MemberDto?> GetMemberDetailsAsync(long customerNumber)
        {
            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member is not null)
            {
                var result = member.ToMemberDto();

                return result;
            }

            return null;
        }

        public async Task<Result<MemberDto>> GetMemberByIdpIdAsync(Guid idpId)
        {
            var member = await memberRepository.GetByIdpIdAsync(idpId);

            if (member is not null)
            {
                return member.ToMemberDto();
            }

            return new NotFound();
        }

        public async Task<Result<MemberDto>> GetMemberByUniqueIdAsync(Guid UniqueId, string appName)
        {
            var member = await memberRepository.GetByUniqueIdAndAppNameAsync(UniqueId, appName);

            if (member is not null)
            {
                return member.ToMemberDto();
            }

            return new NotFound();
        }

        public async Task CreateMemberAsync(MemberDto memberDto)
        {
            var accountStatus = await GetAccountStatus(memberDto.User.UserStatusTypeId);

            var user = new User(memberDto.User.IdpObjectId, memberDto.CustomerNumber, memberDto.User.Email,
                memberDto.User.AuthenticationPhoneNumber, accountStatus.Value);

            var member = new Member(memberDto.CustomerNumber, memberDto.FirstName, memberDto.LastName,
                memberDto.DateOfBirth, memberDto.NINumber, memberDto.Postcode, user);

            await memberRepository.CreateAsync(member);
        }

        public async Task UpdateMemberAsync(MemberDto memberDto)
        {
            var user = new User(memberDto.User.Id, memberDto.User.IdpObjectId, memberDto.CustomerNumber, memberDto.User.Email,
                memberDto.User.AuthenticationPhoneNumber, memberDto.User.UserStatusTypeId);

            var member = new Member(memberDto.CustomerNumber, memberDto.FirstName, memberDto.LastName,
                memberDto.DateOfBirth, memberDto.NINumber, memberDto.Postcode, user);

            await memberRepository.UpdateAsync(member);
        }

        public async Task<Result<MemberDto>> RegisterMemberByCustomerNumberAsync(int id)
        {
            var member = await memberRepository.GetByCustomerNumberAsync(id);
            if (member is not null)
            {
                return member.ToMemberDto();
            }

            return new NotFound();
        }

        public async Task<Result<AccountStatusType>> GetAccountStatus(int id)
        {
            return await userRepository.GetAccountStatusAsync(id);
        }
    }
}
