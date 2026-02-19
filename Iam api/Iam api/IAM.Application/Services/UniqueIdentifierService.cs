using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Domain.Entities;

namespace IAM.Application.Services
{
    public class UniqueIdentifierService(
        IUniqueIdentifierRepository uniqueIdentifierRepository, IMemberRepository memberRepository, IApplicationRepository applicationRepository)
        : IUniqueIdentifierService
    {
        public async Task<Guid?> GetUniqueId(long customerNumber, string applicationExternalId)
        {
            var uniqueIdentifier = await uniqueIdentifierRepository.GetAsync(customerNumber, applicationExternalId);

            if (uniqueIdentifier is null)
            {
                uniqueIdentifier = await GenerateUserUniqueIdentifier(customerNumber, applicationExternalId);
                if (uniqueIdentifier != null)
                {
                    await uniqueIdentifierRepository.CreateAsync(uniqueIdentifier);
                }
            }

            return uniqueIdentifier?.Id;
        }

        public async Task<bool> UpsertAsync(long customerNumber, string applicationName, Guid id)
        {
            var application = await applicationRepository.GetByNameAsync(applicationName);

            if (application is null)
            {
                throw new ApplicationNotFoundException();
            }

            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member is null)
            {
                throw new MemberNotFoundException();
            }

            var prevUniqueIdentifier = await uniqueIdentifierRepository.GetByApplicationNameAsync(customerNumber, applicationName);
            var currUniqueIdentifier = new UserUniqueIdentifier(id, member.User.Id, application.Id);

            await uniqueIdentifierRepository.UpsertAsync(prevUniqueIdentifier, currUniqueIdentifier);

            return prevUniqueIdentifier is not null;
        }

        private async Task<UserUniqueIdentifier?> GenerateUserUniqueIdentifier(long customerNumber, string applicationExternalId)
        {
            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member is null)
            {
                return null;
            }

            var application = await applicationRepository.GetByExternalIdAsync(applicationExternalId);

            if (application is null)
            {
                return null;
            }

            return new UserUniqueIdentifier(member.User.Id, application.Id);
        }
    }
}
