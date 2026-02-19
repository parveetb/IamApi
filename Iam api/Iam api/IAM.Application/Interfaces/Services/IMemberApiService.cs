using IAM.Application.Models.MembersApi;

namespace IAM.Application.Interfaces.Services
{
    public interface IMemberApiService
    {
        Task<MemberApiDto> GetMemberAsync(long customerNumber);
    }
}
