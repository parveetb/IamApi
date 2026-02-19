using IAM.Application.Models;
using IAM.Common.ResultPattern;
using Microsoft.Extensions.Hosting;

namespace IAM.Application.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IProvisioningService
{

    /// <summary>
    /// Called by the Register method in ProvisioningServiceExtensions to register the service with the host builder and setup any dependencies needed for this provisioning service.
    /// The Register method is called during application startup, allowing the provisioning service to be configured and ready for use when needed.
    ///
    /// The method must include the call to AddKeyedScoped<TService>(string key) to register the service with a unique key. The key will be registered against the application in the DB
    /// e.g. builder.Services.AddKeyedScoped<NudgeProvisioningService>("NudgeProvisioningService");
    /// </summary>
    /// <param name="builder"></param>
    public void Register(IHostApplicationBuilder builder);

    /// <summary>
    /// Provisions a user using the provisioning service. This method is called when a user needs to be provisioned in an external system, such as a third-party service.
    /// </summary>
    /// <param name="provisionUser"></param>
    /// <returns></returns>
    public Task<Result> ProvisionAsync(long customerNumber, ApplicationDto application);

    public Task<Result> DeprovisionAsync(long customerNumber, ApplicationDto application);

}