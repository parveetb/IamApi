using IAM.Application.Interfaces.Repositories;
using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Repositories
{
    public class ConsentVersionRepository(IamDbContext dbContext) : IConsentVersionRepository
    {
        public async Task AddAsync(ConsentVersion consentVersion)
        {
            await dbContext.ConsentVersions.AddAsync(consentVersion);
            
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(ConsentVersion consentVersion)
        {
            dbContext.ConsentVersions.Update(consentVersion);

            await dbContext.SaveChangesAsync();
        }

        public async Task<ConsentVersion?> GetCurrentConsentVersionAsync(int applicationId)
        {
            return await dbContext.ConsentVersions
                .Where(c => c.ApplicationId == applicationId && c.ActivationDate <= DateTime.Now)
                .OrderByDescending(c => c.ActivationDate)
                .FirstOrDefaultAsync();
        }

        public async Task<ConsentVersion?> GetByApplicationVersionAsync(int applicationId, decimal version)
        {
            return await dbContext.ConsentVersions
                .Where(c => c.ApplicationId == applicationId && c.Version == version)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ConsentVersion>> GetAllByApplicationAsync(int applicationId)
        {
            return await dbContext.ConsentVersions
                .Where(c => c.ApplicationId == applicationId)
                .OrderByDescending(c => c.ActivationDate)
                .ThenByDescending(c => c.ModifiedTimestamp)
                .ToListAsync();
        }
    }
}
