using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IAM.Application.Interfaces
{
    /// <summary>
    /// Interface allows middleware to be registered from separate classes.
    /// </summary>
    public interface IServiceRegistration
    {
        /// <summary>
        /// Register middleware.
        /// </summary>
        void RegisterServices(IServiceCollection services, IConfigurationRoot configuration);
    }
}
