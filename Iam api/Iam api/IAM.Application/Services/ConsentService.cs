using IAM.Application.Constants;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Domain.Entities;

namespace IAM.Application.Services
{
    public class ConsentService(
        IProvisioningServiceFactory provisioningServiceFactory,
        IMemberApiService memberApiService,
        IIdentityProviderService identityProviderService,
        IApplicationService applicationService,
        IUserApplicationConsentRepository userApplicationConsentRepository,
        IUserRepository userRepository,
        IMemberRepository memberRepository,
        IUniqueIdentifierRepository uniqueIdentifierRepository,
        IConsentVersionRepository consentVersionRepository)
        : IConsentService
    {

        public async Task<ConsentDto?> GetConsentAsync(int customerNumber, string applicationName)
        {
            var result = await applicationService.GetByNameAsync(applicationName);

            if (result.IsNotFound)
            {
                throw new ApplicationNotFoundException();
            }

            var application = result.Value;

            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member is null)
            {
                throw new MemberNotFoundException();
            }

            var currentConsentVersion = application.ConsentVersions
                                               .Where(cv => cv.ActivationDate <= DateTime.Today)
                                               .OrderByDescending(cv => cv.Version)
                                               .FirstOrDefault();

            if (currentConsentVersion is null)
            {
                throw new ConsentVersionNotFoundException();
            }

            var consent = await userApplicationConsentRepository.GetByUserIdAndConsentVersionAsync(member.User.Id, currentConsentVersion.Id);

            if (consent is null)
            {
                return new ConsentDto { IsConsented = false };
            }

            return new ConsentDto { IsConsented = true, ConsentedDate = consent.ModifiedTimestamp };
        }

        public async Task<ConsentDto?> GetConsentAndUniqueIdAsync(int customerNumber, string applicationName)
        {
            var consent = new ConsentDto { IsConsented = false };

            var result = await applicationService.GetByNameAsync(applicationName);

            if (result.IsFailure)
            {
                throw new Exception($"Failed to retrieve application with name {applicationName}. Error: {result.Error.Description}");
            }

            if (result.IsNotFound)
            {
                throw new ApplicationNotFoundException();
            }

            var application = result.Value;

            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member is null)
            {
                throw new MemberNotFoundException();
            }

            var currentConsentVersion = await consentVersionRepository.GetCurrentConsentVersionAsync(application!.Id);

            if (currentConsentVersion is null)
            {
                throw new ConsentVersionNotFoundException();
            }

            var userApplicationConsent = await userApplicationConsentRepository.GetByUserIdAndConsentVersionAsync(member.User.Id, currentConsentVersion!.Id);

            if (userApplicationConsent is null)
            {
                return consent;
            }

            var uniqueIdentifier = await uniqueIdentifierRepository.GetAsync(member.User.Id, application.Id);

            consent.IsConsented = true;
            consent.UniqueIdentifier = uniqueIdentifier?.Id;
            consent.ConsentedDate = userApplicationConsent.ModifiedTimestamp;

            return consent;
        }

        public async Task AddConsentAsync(int customerNumber, string applicationName, bool provisionUser)
        {
            var result = await applicationService.GetByNameAsync(applicationName);

            if (result.IsNotFound)
            {
                throw new ApplicationNotFoundException();
            }

            var application = result.Value;

            var member = await memberRepository.GetByCustomerNumberAsync(customerNumber);

            if (member == null)
            {
                member = await InsertUserDataIntoIamAsync(customerNumber);
            }

            var checkConsent = await GetConsentAsync(customerNumber, applicationName);

            if (checkConsent is not null && !checkConsent.IsConsented)
            {
                if (provisionUser)
                {
                    await provisioningServiceFactory.ProvisionUserAsync(customerNumber, application);
                }

                var consentVersion = await consentVersionRepository.GetCurrentConsentVersionAsync(application.Id);

                if (consentVersion is null)
                {
                    throw new Exception($"Could not create consent for Member, customerNmber: {customerNumber} due to null consent version.");
                }

                var userConsent = new UserConsent(member.User.Id, consentVersion.Id);

                var createdUserConsent = await userApplicationConsentRepository.CreateAsync(userConsent);

                if (createdUserConsent == null)
                {
                    throw new Exception($"Could not create consent for Member, customerNmber: {customerNumber}");
                }
            }
        }

        private async Task<Member> InsertUserDataIntoIamAsync(int customerNumber)
        {
            var identityProviderResult = await identityProviderService.GetIdentityProviderUserAsync(customerNumber);

            var memberApiResult = await memberApiService.GetMemberAsync(customerNumber);

            var accountStatus = await userRepository.GetAccountStatusAsync(1);

            if (identityProviderResult == null || memberApiResult == null)
            {
                throw new NotFoundException("Failed to retrieve user data from IDP or Member Api");
            }

            var member = new Member(customerNumber, memberApiResult.Person.Forename, memberApiResult.Person.Surname);
            var createdMember = await memberRepository.CreateAsync(member);

            if (createdMember == null)
            {
                throw new Exception("Failed to create member in IAM db");
            }

            var user = new User(identityProviderResult.Id, customerNumber, identityProviderResult.AuthenticationEmail, identityProviderResult.PhoneNumber, accountStatus);
            var createdUser = await userRepository.CreateAsync(user);

            if (createdUser == null)
            {
                throw new Exception("Failed to create user in IAM db");
            }

            return createdMember;
        }
    }
}
