using IAM.Domain.Entities;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IUniqueIdentifierRepository
    {
        Task<UserUniqueIdentifier?> GetAsync(long customerNumber, string applicationExternalId);

        Task<UserUniqueIdentifier?> GetByApplicationNameAsync(long customerNumber, string applicationName);

        Task<UserUniqueIdentifier?> GetAsync(int userId, int applicationId);

        Task<UserUniqueIdentifier> CreateAsync(UserUniqueIdentifier uniqueIdentifier);

        Task UpsertAsync(UserUniqueIdentifier? prevUniqueIdentifier, UserUniqueIdentifier currUniqueIdentifier);
    }
}
