using IAM.Application.Interfaces.Repositories;
using IAM.Domain.Entities;

namespace IAM.Infrastructure.Repositories
{
    public class UserRepository(IamDbContext dbContext) : IUserRepository
    {
        public async Task<User> CreateAsync(User user)
        {
            await dbContext.Users.AddAsync(user);

            await dbContext.SaveChangesAsync();

            return user;
        }

        public async Task BatchDeleteAsync(IEnumerable<User> usersToDelete)
        {
            dbContext.RemoveRange(usersToDelete);

            await dbContext.SaveChangesAsync();
        }

        public async Task<AccountStatusType> GetAccountStatusAsync(int id)
        {
            var acccountStatus = await dbContext.AccountStatus.FindAsync(id);

            return acccountStatus;
        }
    }
}
