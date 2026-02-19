using IAM.Domain.Entities;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User> CreateAsync(User user);

        Task BatchDeleteAsync(IEnumerable<User> usersToDelete);
        Task<AccountStatusType> GetAccountStatusAsync(int id);
    }
}
