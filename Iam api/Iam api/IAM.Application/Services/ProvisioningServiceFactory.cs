using IAM.Application.Exceptions;
using IAM.Application.Interfaces;
using IAM.Application.Models;
using IAM.Common.ResultPattern;
using Microsoft.Extensions.DependencyInjection;

namespace IAM.Application.Services;

/// <summary>
/// Generic service wrapper around IProvisioningService to allow for provisioning and de-provisioning of users based on a key stored in the DB
/// </summary>
/// <param name="serviceProvider"></param>
public class ProvisioningServiceFactory(IServiceProvider serviceProvider) : IProvisioningServiceFactory
{
    /// <summary>
    /// Provisioning wrapper.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="serviceKey"></param>
    /// <returns></returns>
    public async Task<Result> ProvisionUserAsync(long customerNumber, ApplicationDto application)
    {
        if (string.IsNullOrEmpty(application.ProvisioningServiceName))
        {
            // Provisioning service empty. Provisioning not required.
            return Result.Success();
        }

        var result = await GetService(application.ProvisioningServiceName).ProvisionAsync(customerNumber, application);
        if (result.IsFailure)
        {
            throw new ProvisioningException(result.Error.Code, result.Error.Description);
        }

        return result;
    }

    /// <summary>
    /// De-provisioning wrapper.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="serviceKey"></param>
    /// <returns></returns>
    public async Task<Result> DeprovisionUserAsync(long customerNumber, ApplicationDto application)
    {
        var result = await GetService(application.ProvisioningServiceName).DeprovisionAsync(customerNumber, application);
        return result;
    }

    private IProvisioningService GetService(string serviceKey) => serviceProvider.GetRequiredKeyedService<IProvisioningService>(serviceKey);
}

