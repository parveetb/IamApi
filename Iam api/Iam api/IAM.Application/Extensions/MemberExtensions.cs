using IAM.Application.Models;
using IAM.Domain.Entities;

namespace IAM.Application.Extensions
{
    public static class MemberExtensions
    {
        public static MemberDto ToMemberDto(this Member member)
        {
            return new MemberDto
            {
                CustomerNumber = member.CustomerNumber,
                FirstName = member.FirstName,
                LastName = member.LastName,
                DateOfBirth = member.DateOfBirth,
                NINumber = member.NINumber,
                Postcode = member.Postcode,
                User = new UserDto
                {
                    Id = member.User.Id,
                    IdpObjectId = member.User.IdpObjectId,
                    Email = member.User.Email,
                    AuthenticationPhoneNumber = member.User.AuthenticationPhoneNumber,
                    UserStatusTypeId = member.User.AccountStatusTypeId,
                    UserStatus = member.User.AccountStatusType.Description,
                }
            };
        }
    }
}
