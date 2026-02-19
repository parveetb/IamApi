using IAM.Domain.Entities;
using IAM.Application.Models;

namespace IAM.Application.Interfaces.Services
{
    public interface IConsentService
    {
        /// <summary>
        /// Checks if the member has consented to the application and returns the details.
        /// </summary>
        /// <param name="customerNumber">Customer number for member.</param>
        /// <param name="applicationName"></param>
        /// <returns></returns>
        Task<ConsentDto?> GetConsentAsync(int customerNumber, string applicationName);

        /// <summary>
        /// Checks if the member has consented to the application and returns details plus the unique id if it exsits.
        /// </summary>
        /// <param name="customerNumber">Customer number for member.</param>
        /// <param name="applicationName"></param>
        /// <returns></returns>
        Task<ConsentDto?> GetConsentAndUniqueIdAsync(int customerNumber, string applicationName);

        /// <summary>
        /// Add consent for the application and provisions the user if provisionUser is true.
        /// </summary>
        /// <param name="customerNumber">Customer number for member.</param>
        /// <param name="applicationName">Name of the application to provision</param>
        /// <param name="provisionUser">Trigger provisioning of the user to the third party system</param>
        /// <returns></returns>
        Task AddConsentAsync(int customerNumber, string applicationName, bool provisionUser);
    }
}
