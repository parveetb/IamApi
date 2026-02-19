using IAM.Domain.Entities;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IMemberRepository
    {
        Task<Member?> GetByCustomerNumberAsync(long customerNumber);

        Task<IEnumerable<Member>> GetByCustomerNumbersAsync(IEnumerable<int> customerNumbers);

        Task<Member?> GetByIdpIdAsync(Guid idpId);

        Task<Member?> GetByUniqueIdAndAppNameAsync(Guid UniqueId, string appName);

        Task<Member> CreateAsync(Member member);

        Task BatchCreateAsync(IEnumerable<Member> members);

        Task UpdateAsync(Member member);
    }
}
