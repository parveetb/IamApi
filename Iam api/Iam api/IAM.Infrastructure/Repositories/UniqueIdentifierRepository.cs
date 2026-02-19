using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Repositories
{
    public class UniqueIdentifierRepository(IamDbContext dbContext) : IUniqueIdentifierRepository
    {
        public async Task<UserUniqueIdentifier?> GetAsync(long customerNumber, string applicationExternalId)
        {
            return await dbContext.UniqueIdentifiers
                .Where(ui => ui.User.Member.CustomerNumber == customerNumber && ui.Application.ExternalId == applicationExternalId)
                .FirstOrDefaultAsync();
        }

        public async Task<UserUniqueIdentifier?> GetByApplicationNameAsync(long customerNumber, string applicationName)
        {
            return await dbContext.UniqueIdentifiers
                .Where(ui => ui.User.Member.CustomerNumber == customerNumber && ui.Application.Name == applicationName)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<UserUniqueIdentifier?> GetAsync(int userId, int applicationId)
        {
            return await dbContext.UniqueIdentifiers
                .Where(ui => ui.UserId == userId && ui.ApplicationId == applicationId)
                .FirstOrDefaultAsync();
        }

        public async Task<UserUniqueIdentifier> CreateAsync(UserUniqueIdentifier uniqueIdentifier)
        {
            try
            {
                await dbContext.UniqueIdentifiers.AddAsync(uniqueIdentifier);
                await dbContext.SaveChangesAsync();
                return uniqueIdentifier;
            }
            catch (DbUpdateException exception)
            {
                throw new ApplicationExistsException(exception);
            }

        }

        public async Task UpsertAsync(UserUniqueIdentifier? prevUniqueIdentifier, UserUniqueIdentifier currUniqueIdentifier)
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            if (prevUniqueIdentifier is not null)
            {
                dbContext.Remove(prevUniqueIdentifier);

                await dbContext.SaveChangesAsync();
            }

            await dbContext.UniqueIdentifiers.AddAsync(currUniqueIdentifier);

            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
    }
}
