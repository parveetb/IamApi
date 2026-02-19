using IAM.Application.Models;
using IAM.Common.ResultPattern;

namespace IAM.Application.Interfaces
{
    public interface IProvisioningServiceFactory
    {
        /// <summary>
        /// Provisions a user using the  service for the specified application name.
        /// </summary>
        /// <param name="applicationName">The name of the application.</param>
        /// <returns>An instance of Result.</returns>
        public Task<Result> ProvisionUserAsync(long customerNumber, ApplicationDto application);

        /// <summary>
        /// Deprovisions a user using the service for the specified application name and customer number.
        /// </summary>
        /// <param name="applicationName">The name of the application.</param>
        /// <param name="customerNumber">The customer number.</param>
        /// <returns>An instance of Result.</returns>
        public Task<Result> DeprovisionUserAsync(long customerNumber, ApplicationDto application);
    }
}