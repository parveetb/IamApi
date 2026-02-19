using IAM.Application.Interfaces.Repositories;
using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Repositories
{
    public class MemberRepository(IamDbContext dbContext) : IMemberRepository
    {
        public async Task<Member?> GetByCustomerNumberAsync(long customerNumber)
        {
            return await dbContext.Set<Member>()
                .Where(m => m.CustomerNumber == customerNumber)
                .Include(m => m.User)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Member>> GetByCustomerNumbersAsync(IEnumerable<int> customerNumbers) =>
            await dbContext.Set<Member>()
                 .Where(m => customerNumbers.Contains(m.CustomerNumber))
                 .Include(m => m.User)
                 .ToListAsync();

        public async Task<Member?> GetByIdpIdAsync(Guid idpId)
        {
            return await dbContext.Set<Member>()
                .Where(m => m.User.IdpObjectId == idpId)
                .Include(m => m.User)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<Member?> GetByUniqueIdAndAppNameAsync(Guid UniqueId, string appName)
        {
            var uniqueIdentifier = await
                dbContext.UniqueIdentifiers
                    .AsNoTracking()
                    .Include(userUniqueIdentifier => userUniqueIdentifier.User)
                    .ThenInclude(user => user.Member)
                    .FirstOrDefaultAsync(u => u.Application.Name == appName && u.Id == UniqueId);

            if (uniqueIdentifier == null)
            {
                return null;
            }

            return uniqueIdentifier.User.Member;
        }

        public async Task<Member> CreateAsync(Member member)
        {
            dbContext.Set<Member>().Add(member);

            await dbContext.SaveChangesAsync();

            return member;
        }

        public async Task BatchCreateAsync(IEnumerable<Member> members)
        {
            dbContext.Set<Member>().AddRange(members);

            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Member member)
        {
            dbContext.Members.Update(member);

            await dbContext.SaveChangesAsync();
        }
    }
}
