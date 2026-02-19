using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Common.ResultPattern;

namespace IAM.Application.Services
{
    public class ApplicationService(IApplicationRepository applicationRepository, IConsentVersionService consentVersionService)
        : IApplicationService
    {
        public async Task<Result<List<ApplicationDto>>> GetAllAsync()
        {
            var applications = await applicationRepository.GetAllAsync();

            return applications.Select(application => new ApplicationDto
            {
                Id = application.Id,
                ExternalId = application.ExternalId,
                Name = application.Name,
                ProvisioningServiceName = application.ProvisioningServiceName
            })
            .ToList();
        }

        public async Task<Result<ApplicationDto>> GetByIdAsync(int id)
        {
            var application = await applicationRepository.GetByIdAsync(id);

            if (application is null)
            {
                return new NotFound();
            }

            return new ApplicationDto
            {
                Id = application.Id,
                ExternalId = application.ExternalId,
                Name = application.Name,
                ProvisioningServiceName = application.ProvisioningServiceName
            };
        }

        public async Task<Result<ApplicationDto>> GetByNameAsync(string name)
        {
            var application = await applicationRepository.GetByNameAsync(name);

            if (application is null)
            {
                return new NotFound();
            }

            var consentVersions = await consentVersionService.GetAllByApplicationAsync(application.Id);

            return new ApplicationDto
            {
                Id = application.Id,
                ExternalId = application.ExternalId,
                Name = application.Name,
                ProvisioningServiceName = application.ProvisioningServiceName,
                ConsentVersions = consentVersions
            };
        }

        public async Task<Result<ApplicationDto>> CreateApplicationAsync(CreateApplicationDto createDto)
        {
            ArgumentNullException.ThrowIfNull(createDto);

            var application = new Domain.Entities.Application(createDto.Name, createDto.ExternalId, createDto.ProvisioningServiceName);

            var createdApplication = await applicationRepository.AddAsync(application);

            var consentVersionDto = new ConsentVersionDto
            {
                ApplicationId = createdApplication.Id,
                Version = 1.0m,
                ActivationDate = DateTime.Today
            };

            await consentVersionService.CreateConsentVersionAsync(consentVersionDto);

            return new ApplicationDto
            {
                Id = createdApplication.Id,
                ExternalId = createdApplication.ExternalId,
                Name = createdApplication.Name,
                ProvisioningServiceName = createdApplication.ProvisioningServiceName
            };
        }
    }
}
