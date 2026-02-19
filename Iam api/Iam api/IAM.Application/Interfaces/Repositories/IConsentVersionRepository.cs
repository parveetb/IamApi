using IAM.Domain.Entities;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IConsentVersionRepository
    {
        Task AddAsync(ConsentVersion consentVersion);

        Task UpdateAsync(ConsentVersion consentVersion);

        Task<ConsentVersion?> GetCurrentConsentVersionAsync(int applicationId);

        Task<ConsentVersion?> GetByApplicationVersionAsync(int applicationId, decimal version);

        Task<List<ConsentVersion>> GetAllByApplicationAsync(int applicationId);
    }
}
