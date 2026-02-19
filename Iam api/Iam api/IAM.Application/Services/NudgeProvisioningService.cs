using System.ComponentModel.Design;
using System.Net;
using System.Text;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.Nudge;
using IAM.Common.ResultPattern;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using Polly;

namespace IAM.Application.Services
{
    public class NudgeProvisioningService : IProvisioningService
    {
        private ILogger<NudgeProvisioningService> logger;
        private IUniqueIdentifierService uniqueIdentifierService;
        private IMemberApiService memberApiService;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public NudgeProvisioningService(
            IHttpClientFactory httpClientFactory,
            ILogger<NudgeProvisioningService> logger,
            IConfiguration configuration,
            IUniqueIdentifierService uniqueIdentifierService,
            IMemberApiService memberApiService)
        {
            this.httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            this.uniqueIdentifierService = uniqueIdentifierService ?? throw new ArgumentNullException(nameof(uniqueIdentifierService));
            this.memberApiService = memberApiService ?? throw new ArgumentNullException(nameof(memberApiService));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public NudgeProvisioningService()
        {
            // This constructor is intentionally left empty.
            // The actual constructor with parameters is used for dependency injection.
        }

        public void Register(IHostApplicationBuilder builder)
        {

            var nudgeApiSubscriptionKey = builder.Configuration.GetValue<string>("NudgeApi:ApimKey");
            var nudgeBaseAddress = builder.Configuration.GetValue<string>("NudgeApi:Url");
            var nudgeHttpTimeout = builder.Configuration.GetValue<TimeSpan>("NudgeApi:HttpTimeout");
            int nudgeMaxRetryAttempts = builder.Configuration.GetValue<Int16>("NudgeApi:MaxRetryAttempts");

            ArgumentException.ThrowIfNullOrEmpty(nudgeApiSubscriptionKey, "NudgeApi:ApimKey");
            ArgumentException.ThrowIfNullOrEmpty(nudgeBaseAddress, "NudgeApi:Url");

            builder.Services.AddHttpClient<NudgeProvisioningService>(
                    client =>
                    {
                        client.BaseAddress = new Uri(nudgeBaseAddress);
                        client.DefaultRequestHeaders.Accept.Add(
                            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", nudgeApiSubscriptionKey);

                    })
                .AddStandardResilienceHandler(options =>
                {
                    options.AttemptTimeout = new HttpTimeoutStrategyOptions()
                    {
                        Timeout = nudgeHttpTimeout
                    };
                    options.TotalRequestTimeout = new HttpTimeoutStrategyOptions()
                    {
                        Timeout = nudgeHttpTimeout.Multiply(nudgeMaxRetryAttempts),
                    };
                    options.Retry = new HttpRetryStrategyOptions
                    {
                        MaxRetryAttempts = nudgeMaxRetryAttempts
                    };
                    options.CircuitBreaker = new HttpCircuitBreakerStrategyOptions
                    {
                        SamplingDuration = nudgeHttpTimeout.Multiply(nudgeMaxRetryAttempts)
                    };
                });

            builder.Services.AddKeyedScoped<IProvisioningService, NudgeProvisioningService>("NudgeProvisioningService");
        }

        public async Task<Result> ProvisionAsync(long customerNumber, ApplicationDto application)
        {

            /// assemble user object, call other service.
            var uniqueIdentifier = await uniqueIdentifierService.GetUniqueId(customerNumber, application.Name);

            // Can remove this and use member once Account migration work is complete and user record exists in IAM
            var memberApiUser = await memberApiService.GetMemberAsync(customerNumber);
            var userToProvision = new NudgeUser
            {
                UniqueIdentifier = uniqueIdentifier.ToString().ToLower(),
                FirstName = memberApiUser.Person.Forename,
                LastName = memberApiUser.Person.Surname,
                Email = memberApiUser.Person
                    .EmailAddress, // Do we use member api email address, or one they signed in with?
                CountryCode = "GBR",
                AdditionalFields = new Dictionary<string, string>
                {
                    {
                        "CompanyCode", memberApiUser.Person.CurrentEmployerId?.ToString() ?? "PP Default"
                    }
                }
            };

            return await ProvisionUserAsync(userToProvision);

        }

        public Task<Result> DeprovisionAsync(long customerNumber, ApplicationDto application)
        {
            throw new NotImplementedException();
        }



        private async Task<Result> ProvisionUserAsync(NudgeUser user)
        {
            var usersContent = new StringContent(
                JsonConvert.SerializeObject(new List<NudgeUser> { user }),
                Encoding.UTF8,
                "application/json");

            using var client = httpClientFactory.CreateClient(nameof(NudgeProvisioningService));
            using var response = await client.PostAsync("nudge/api/v1/User/ProvisionMinData", usersContent);

            if (!response.IsSuccessStatusCode)
            {
                await ProcessNudgeApiResponseErrorAsync(response);
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<SucessfulResponse>(responseContent);

            var secondsToWait = configuration.GetValue<int>("NudgeApi:SecondsToWait");
            var endTime = DateTime.Now.AddSeconds(secondsToWait);

            while (endTime > DateTime.Now)
            {
                await Task.Delay(500); // Wait for half second before checking.

                var statusResult = await CheckProvisioningStatus(result.RequestId);
                if (!statusResult.IsInProgress)
                {
                    return statusResult;
                }
            }

            return Result.Failure(new Error("NUDGE003", "NUDGE: Timed out while waiting for a response from Nudge"));
        }

        public async Task<Result> DeprovisionUserAsync(Guid uniqueIdentifier)
        {
            var usersContent = new StringContent(
                JsonConvert.SerializeObject(new List<Guid> { uniqueIdentifier }),
                Encoding.UTF8,
                "application/json");

            using var client = httpClientFactory.CreateClient(nameof(NudgeProvisioningService));
            using var response = await client.PostAsync("nudge/api/v1/User/Deprovision", usersContent);

            if (!response.IsSuccessStatusCode)
            {
                await ProcessNudgeApiResponseErrorAsync(response);
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<SucessfulResponse>(responseContent);

            var secondsToWait = configuration.GetValue<int>("NudgeApi:SecondsToWait");
            var endTime = DateTime.Now.AddSeconds(secondsToWait);

            while (endTime > DateTime.Now)
            {
                var status = await CheckProvisioningStatus(result.RequestId);
                if (status.IsSuccess)
                {
                    return Result.Success();
                }

                if (status.IsFailure)
                {
                    throw new Exception($"Provisioning failed in Nudge: {status.Error.Description}");
                }

                await Task.Delay(500); // Wait for half second before checking again
            }
            return Result.Failure(new Error("NUDGE003", "NUDGE: Timed out while waiting for a response from Nudge"));
        }

        private async Task<Result> CheckProvisioningStatus(Guid requestId)
        {
            using var client = httpClientFactory.CreateClient(nameof(NudgeProvisioningService));
            var status = await client.GetAsync($"nudge/api/v1/User/GetStatus?requestId={requestId}");
            if (!status.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get provisioning status from Nudge. Status code: {status.StatusCode}, Reason: {status.ReasonPhrase}");
            }

            var statusContent = await status.Content.ReadAsStringAsync();
            var statusResult = JsonConvert.DeserializeObject<NudgeRequestStatusResult>(statusContent);

            switch (statusResult.RequestStatus)
            {
                case "Processing":
                    return Result.InProgress();
                case "Failed":

                    var errorList = statusResult.Errors.Select(err => err.Message);

                    logger.LogError("NUDGE0002", errorList);
                    return Result.Failure(new Error("NUDGE0002", "One or more provisioning errors occured."));

                case "Completed":
                    return Result.Success();
                default:
                    //todo: log an unknown status
                    return Result.Failure(new Error("NUDGE0001", "The request status is unknown."));
            }
        }

        private async Task ProcessNudgeApiResponseErrorAsync(HttpResponseMessage response)
        {
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var result = JsonConvert.DeserializeObject<UnauthorisedResponse>(responseContent);

                throw new UnauthorizedAccessException("The Nudge token is not provided in the header or is an incorrect header or the token may have expired.");
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new BadRequestException();
            }

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                throw new TooManyRequestsException();
            }

            if (response.StatusCode == HttpStatusCode.InternalServerError)
            {
                throw new Exception("Nudge internal server error.");
            }

            throw new Exception($"Nudge unknown error: {response.ReasonPhrase}");
        }

        
    }
}