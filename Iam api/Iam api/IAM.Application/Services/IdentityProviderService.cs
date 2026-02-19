using IAM.Application.Configuration;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models.IdentityProvider;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using System.Net;

namespace IAM.Application.Services
{
    public class IdentityProviderService(GraphServiceClient graphServiceClient, IOptions<AzureAdOptions> azureAdOptions, ILogger<IdentityProviderService> logger) : IIdentityProviderService
    {
        private const string Id = "id";
        private const string DisplayName = "displayName";
        private const string GivenName = "givenName";
        private const string Surname = "surname";
        private const string PostalCode = "postalCode";
        private const string Identities = "identities";
        private const string EmailAddress = "emailAddress";

        private const string DefaultPassword = "Bce123#";
        private static readonly string[] PasswordPolicies = ["DisablePasswordExpiration", "DisableStrongPassword"];

        public async Task<IdentityDto?> GetIdentityProviderUserAsync(long customerNumber)
        {
            var result = await graphServiceClient.Users.GetAsync(requestConfiguration =>
            {
                requestConfiguration.QueryParameters.Select = [Id, DisplayName, GivenName, Surname, PostalCode, Identities];
                requestConfiguration.QueryParameters.Filter = FilterByCustomerNumber(customerNumber);
            });

            var user = result?.Value?.FirstOrDefault();

            if (user is null)
            {
                return null;
            }

            var phoneNumber = await graphServiceClient.Users[user.Id].Authentication.PhoneMethods.GetAsync();

            return BuildIdentity(user, phoneNumber);
        }

        public async Task<IDictionary<int, Guid>> BatchCreateUsersAsync(IEnumerable<CreateIdpUserDto> users)
        {
            Dictionary<int, Guid> results = [];
            Dictionary<Guid, int> usersCreationTracker = [];

            var batchRequestContent = new BatchRequestContentCollection(graphServiceClient);

            foreach (var user in users)
            {
                User userToCreate = GetUser(user);

                var createRequest = graphServiceClient.Users.ToPostRequestInformation(userToCreate);
                var requestId = await batchRequestContent.AddBatchRequestStepAsync(createRequest);

                usersCreationTracker.Add(Guid.Parse(requestId), user.CustomerNumber);
            }

            var batchResponse = await graphServiceClient.Batch.PostAsync(batchRequestContent);
            var responses = await batchResponse.GetResponsesStatusCodesAsync();

            foreach (var response in responses)
            {
                var requestId = Guid.Parse(response.Key);
                usersCreationTracker.TryGetValue(requestId, out var customerNumber);

                if (response.Value is HttpStatusCode.Created)
                {
                    var userCreated = await batchResponse.GetResponseByIdAsync<User>(requestId.ToString());

                    results[customerNumber] = Guid.Parse(userCreated!.Id!);
                }
                else
                {
                    logger.LogError("Unable to create a new B2C user with customer number {customerNumber}.", customerNumber);
                }
            }

            return results;
        }

        public async Task BatchDeleteUsersAsync(IEnumerable<Guid> idpUserIds)
        {
            Dictionary<Guid, Guid> usersDeleteTracker = [];
            var batchRequestContent = new BatchRequestContentCollection(graphServiceClient);

            foreach (var idpUserId in idpUserIds)
            {
                var deleteRequest = graphServiceClient.Users[idpUserId.ToString()].ToDeleteRequestInformation();
                var requestId = await batchRequestContent.AddBatchRequestStepAsync(deleteRequest);

                usersDeleteTracker.Add(Guid.Parse(requestId), idpUserId);
            }

            var batchResponse = await graphServiceClient.Batch.PostAsync(batchRequestContent);
            var responses = await batchResponse.GetResponsesStatusCodesAsync();

            var failedRequests = responses.Where(response => response.Value is not HttpStatusCode.NoContent);

            foreach (var failedRequest in failedRequests)
            {
                var requestId = Guid.Parse(failedRequest.Key);
                var idpObjectId = usersDeleteTracker[requestId];
                logger.LogError("Unable to delete B2C user with IDP object ID {customerNumber}.", idpObjectId);
            }
        }

        private string FilterByCustomerNumber(long customerNumber) => $"extension_{azureAdOptions.Value.ExtensionAppClientId}_customerNumber eq '{customerNumber}' ";

        private User GetUser(CreateIdpUserDto user) =>
            new()
            {
                GivenName = user.FirstName,
                Surname = user.LastName,
                DisplayName = $"{user.FirstName} {user.LastName}",
                Identities = [new() { SignInType = EmailAddress, Issuer = azureAdOptions.Value.Domain, IssuerAssignedId = user.Email }],
                Mail = user.Email,
                PasswordProfile = new()
                {
                    Password = DefaultPassword,
                    ForceChangePasswordNextSignIn = false,
                },
                PasswordPolicies = string.Join(", ", PasswordPolicies),
                AdditionalData = GetUserAdditionalData(user),
            };

        private Dictionary<string, object> GetUserAdditionalData(CreateIdpUserDto user)
        {
            var extensionAppClientId = azureAdOptions.Value.ExtensionAppClientId;

            return new Dictionary<string, object>
            {
                { $"extension_{extensionAppClientId}_customerNumber", user.CustomerNumber },
                { $"extension_{extensionAppClientId}_memorableWordAttempts", 0 },
                { $"extension_{extensionAppClientId}_memorableWordAttemptsCountExceeded", false },
                { $"extension_{extensionAppClientId}_isSystemUser", true },
                { $"extension_{extensionAppClientId}_isMigrated", true },
            };
        }

        private static IdentityDto BuildIdentity(User user, PhoneAuthenticationMethodCollectionResponse? phoneNumber) =>
            new()
            {
                Id = Guid.Parse(user.Id),
                DisplayName = user.DisplayName,
                GivenName = user.GivenName,
                PostalCode = user.PostalCode,
                Surname = user.Surname,
                AuthenticationEmail = user.Identities?.FirstOrDefault(identity => identity.SignInType == EmailAddress)?.IssuerAssignedId,
                PhoneNumber = phoneNumber?.Value?.FirstOrDefault()?.PhoneNumber,
            };
    }
}
