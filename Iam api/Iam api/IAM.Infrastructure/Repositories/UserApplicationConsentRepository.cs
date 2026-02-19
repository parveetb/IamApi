using IAM.Application.Interfaces.Repositories;
using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Repositories
{
    public class UserApplicationConsentRepository : IUserApplicationConsentRepository
    {
        private readonly IamDbContext _dbContext;

        public UserApplicationConsentRepository(IamDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserConsent> CreateAsync(UserConsent consent)
        {
            _dbContext.UserApplicationConsents.Add(consent);
            await _dbContext.SaveChangesAsync();
            return consent;
        }

        public async Task<UserConsent?> GetByUserIdAndConsentVersionAsync(int userId, int consentVersionId)
        {
            return await _dbContext.UserApplicationConsents
                .Where(c => c.UserId == userId && c.ConsentVersionId == consentVersionId)
                .FirstOrDefaultAsync();
        }

        public async Task<UserConsent> UpdateAsync(UserConsent consent)
        {
            _dbContext.UserApplicationConsents.Update(consent);
            await _dbContext.SaveChangesAsync();
            return consent;
        }
    }
}
