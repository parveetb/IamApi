using IAM.Common.ResultPattern;
using IAM.Application.Models;

namespace IAM.Application.Interfaces.Services
{
    public interface IConsentVersionService
    {
        Task CreateConsentVersionAsync(ConsentVersionDto consentVersionDto);

        Task UpdateConsentVersionAsync(ConsentVersionDto consentVersionDto);

        Task<Result<ConsentVersionDto?>> GetByApplicationVersionAsync(string application, decimal version);

        Task<List<ConsentVersionDto>> GetAllByApplicationAsync(int applicationId);

        Task CreateConsentVersionAsync(ConsentVersionDto consentVersionDto, string applicationName);
    }
}