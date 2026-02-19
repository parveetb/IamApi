using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Common.ResultPattern;
using IAM.Domain.Entities;

namespace IAM.Application.Services
{
    public class ConsentVersionService(IConsentVersionRepository consentVersionRepository,
        IApplicationRepository applicationRepository) : IConsentVersionService
    {
        public async Task CreateConsentVersionAsync(ConsentVersionDto consentVersionDto, string applicationName)
        {
            var application = await applicationRepository.GetByNameAsync(applicationName);

            if (application is null)
            {
                throw new ApplicationNotFoundException();
            }

            consentVersionDto.ApplicationId = application.Id;

            await CreateConsentVersionAsync(consentVersionDto);
        }

        public async Task CreateConsentVersionAsync(ConsentVersionDto consentVersionDto)
        {
            var consentVersion = new ConsentVersion(consentVersionDto.ApplicationId, consentVersionDto.Version,
                consentVersionDto.ActivationDate);

            await consentVersionRepository.AddAsync(consentVersion);
        }

        public async Task UpdateConsentVersionAsync(ConsentVersionDto consentVersionDto)
        {
            var consentVersion = await consentVersionRepository.GetByApplicationVersionAsync(consentVersionDto.ApplicationId, consentVersionDto.Version);

            if (consentVersion is not null)
            {
                consentVersion.ActivationDate = consentVersionDto.ActivationDate;

                await consentVersionRepository.UpdateAsync(consentVersion);
            }
        }

        public async Task<Result<ConsentVersionDto?>> GetByApplicationVersionAsync(string applicationName, decimal version)
        {
            var application = await applicationRepository.GetByNameAsync(applicationName);

            if (application is null)
            {
                throw new ApplicationNotFoundException();
            }

            var consentVersion = await consentVersionRepository.GetByApplicationVersionAsync(application.Id, version);

            if (consentVersion is null)
            {
                return new NotFound();
            }

            return new ConsentVersionDto
            {
                ApplicationId = consentVersion.ApplicationId,
                Version = consentVersion.Version,
                ActivationDate = consentVersion.ActivationDate
            };
        }

        public async Task<List<ConsentVersionDto>> GetAllByApplicationAsync(int applicationId)
        {
            var consentVersions = await consentVersionRepository.GetAllByApplicationAsync(applicationId);

            return consentVersions.Select(consentVersion => new ConsentVersionDto
            {
                Id = consentVersion.Id,
                ApplicationId = consentVersion.ApplicationId,
                Version = consentVersion.Version,
                ActivationDate = consentVersion.ActivationDate
            }).ToList();
        }
    }
}
