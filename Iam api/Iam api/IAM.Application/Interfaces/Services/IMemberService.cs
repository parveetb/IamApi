using IAM.Application.Models;
using IAM.Common.ResultPattern;

namespace IAM.Application.Interfaces.Services
{
    public interface IMemberService
    {
        Task<MemberDto> GetMemberAsync(long customerNumber);

        Task<MemberDto?> GetMemberDetailsAsync(long customerNumber);

        Task<Result<MemberDto>> GetMemberByIdpIdAsync(Guid IdpId);

        Task<Result<MemberDto>> GetMemberByUniqueIdAsync(Guid UniqueId, string appName);

        Task CreateMemberAsync(MemberDto memberDto);

        Task UpdateMemberAsync(MemberDto memberDto);
    }
}
