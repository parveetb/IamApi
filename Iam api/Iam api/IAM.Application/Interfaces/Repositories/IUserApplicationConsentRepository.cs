using IAM.Domain.Entities;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IUserApplicationConsentRepository
    {
        Task<UserConsent> CreateAsync(UserConsent consent);

        Task<UserConsent?> GetByUserIdAndConsentVersionAsync(int userId, int consentVersionId);

        Task<UserConsent> UpdateAsync(UserConsent consent);
    }
}
