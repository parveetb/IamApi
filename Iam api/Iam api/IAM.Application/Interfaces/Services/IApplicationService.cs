using IAM.Application.Models;
using IAM.Common.ResultPattern;

namespace IAM.Application.Interfaces.Services
{
    public interface IApplicationService
    {
        Task<Result<List<ApplicationDto>>> GetAllAsync();

        Task<Result<ApplicationDto>> GetByIdAsync(int id);

        Task<Result<ApplicationDto>> GetByNameAsync(string name);

        Task<Result<ApplicationDto>> CreateApplicationAsync(CreateApplicationDto createDto);
    }
}
