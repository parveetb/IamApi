namespace IAM.Application.Interfaces.Repositories
{
    public interface IApplicationRepository
    {
        Task<Domain.Entities.Application?> GetByIdAsync(int id);

        Task<Domain.Entities.Application?> GetByNameAsync(string name);

        Task<Domain.Entities.Application?> GetByExternalIdAsync(string externalId);

        Task<List<Domain.Entities.Application>> GetAllAsync();

        Task<Domain.Entities.Application> AddAsync(Domain.Entities.Application application);

        Task UpdateAsync(Domain.Entities.Application application);

        Task DeleteAsync(int id);
    }
}
