using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Entities = IAM.Domain.Entities;

namespace IAM.Infrastructure.Repositories
{
    public class ApplicationRepository(IamDbContext dbContext) : IApplicationRepository
    {
        public async Task<Entities.Application?> GetByIdAsync(int id)
        {
            return await dbContext.Applications
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<Entities.Application?> GetByNameAsync(string name)
        {
            return await dbContext.Applications
                .Where(a => a.Name.ToLower() == name.ToLower())
                .FirstOrDefaultAsync();
        }

        public async Task<Entities.Application?> GetByExternalIdAsync(string externalId)
        {
            return await dbContext.Applications
                .Where(a => a.ExternalId.ToLower() == externalId.ToLower())
                .FirstOrDefaultAsync();
        }

        public async Task<List<Entities.Application>> GetAllAsync()
        {
            return await dbContext.Applications
                .ToListAsync();
        }

        public async Task<Entities.Application> AddAsync(Entities.Application application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            try
            {
                await dbContext.Applications.AddAsync(application);
                await dbContext.SaveChangesAsync();
                
                return application;
            }
            catch (DbUpdateException exception)
            {
                throw new ApplicationExistsException(exception);
            }
        }

        public async Task UpdateAsync(Entities.Application application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            dbContext.Applications.Update(application);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var application = await GetByIdAsync(id);
            if (application == null)
                throw new KeyNotFoundException("Application not found.");

            dbContext.Applications.Remove(application);
            await dbContext.SaveChangesAsync();
        }
    }
}
