using IAM.Application.Models;
using IAM.Common.ResultPattern;

namespace IAM.Application.Interfaces.Services
{
    public interface ISeedDataService
    {
        Task<Result<IEnumerable<(int customerNumber, Guid idpObjectId)>>> BatchCreateMembersAsync(IEnumerable<MemberDto> members);

        Task BatchDeleteUsersAsync(IEnumerable<int> customerNumbers);
    }
}
