using IAM.Application.Models.IdentityProvider;

namespace IAM.Application.Interfaces.Services
{
    public interface IIdentityProviderService
    {
        Task<IdentityDto?> GetIdentityProviderUserAsync(long customerNumber);

        Task<IDictionary<int, Guid>> BatchCreateUsersAsync(IEnumerable<CreateIdpUserDto> users);

        Task BatchDeleteUsersAsync(IEnumerable<Guid> idpUserIds);
    }
}