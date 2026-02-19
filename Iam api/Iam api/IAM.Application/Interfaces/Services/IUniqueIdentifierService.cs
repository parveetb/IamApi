using System.Net;

namespace IAM.Application.Interfaces.Services
{
    public interface IUniqueIdentifierService
    {
        Task<Guid?> GetUniqueId(long customerNumber, string applicationExternalId);

        Task<bool> UpsertAsync(long customerNumber, string applicationName, Guid id);
    }
}
