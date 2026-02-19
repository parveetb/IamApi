using AwesomeAssertions;
using IAM.Application.Configuration;
using IAM.Application.Models.IdentityProvider;
using IAM.Application.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using Moq;
using System.Net;
using System.Text;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class IdentityProviderServiceTests
    {
        private const string EmailAddress = "emailAddress";
        private static readonly AzureAdOptions AzureAdOptions = new() { ExtensionAppClientId = Guid.NewGuid().ToString("N"), Domain = "test.onmicrosoft.com" };

        private readonly Mock<IRequestAdapter> _mockRequestAdapter = new();
        private readonly Mock<ILogger<IdentityProviderService>> _loggerMock = new();
        private readonly IdentityProviderService _sut;

        public IdentityProviderServiceTests()
        {
            var mockSerializationWriterFactory = new Mock<ISerializationWriterFactory>();
            mockSerializationWriterFactory.Setup(factory => factory.GetSerializationWriter(It.IsAny<string>()))
                .Returns((string _) => new JsonSerializationWriter());
            _mockRequestAdapter.SetupGet(adapter => adapter.SerializationWriterFactory).Returns(mockSerializationWriterFactory.Object);
            _mockRequestAdapter.SetupGet(adapter => adapter.BaseUrl).Returns("http://graph.test.internal/mock");

            var graphClientMock = new Mock<GraphServiceClient>(_mockRequestAdapter.Object, string.Empty);

            var optionsMock = new Mock<IOptions<AzureAdOptions>>();
            optionsMock.Setup(option => option.Value).Returns(AzureAdOptions);

            _sut = new IdentityProviderService(graphClientMock.Object, optionsMock.Object, _loggerMock.Object);
        }

        [TestMethod]
        public async Task GetIdentityProviderUserAsync_UserExistsWithEmailAndPhoneNumber_ReturnsIdentityDto()
        {
            // Arrange
            User user = new()
            {
                Id = Guid.NewGuid().ToString(),
                DisplayName = Guid.NewGuid().ToString(),
                GivenName = Guid.NewGuid().ToString(),
                Surname = Guid.NewGuid().ToString(),
                PostalCode = Guid.NewGuid().ToString(),
                Identities =
                [
                    new() { SignInType = Guid.NewGuid().ToString() },
                    new() { SignInType = EmailAddress, IssuerAssignedId = Guid.NewGuid().ToString() },
                ]
            };

            MockGraphRequestResponse(new UserCollectionResponse { Value = [user] }, Method.GET);

            PhoneAuthenticationMethod phoneAuthenticationMethod = new() { PhoneNumber = Guid.NewGuid().ToString() };

            MockGraphRequestResponse(new PhoneAuthenticationMethodCollectionResponse { Value = [phoneAuthenticationMethod] }, Method.GET);

            // Act
            var result = await _sut.GetIdentityProviderUserAsync(1234);

            // Assert
            result.Should().BeEquivalentTo(user, opts => opts.ExcludingMissingMembers().Excluding(expected => expected.Id));
            result.Id.ToString().Should().BeEquivalentTo(user.Id);
            result.AuthenticationEmail.Should().Be(user.Identities[1].IssuerAssignedId);
            result.PhoneNumber.Should().Be(phoneAuthenticationMethod.PhoneNumber);
        }

        [TestMethod]
        public async Task GetIdentityProviderUserAsync_UserExistsWithoutEmailAndPhoneNumber_ReturnsIdentityDto()
        {
            // Arrange
            User user = new()
            {
                Id = Guid.NewGuid().ToString(),
                DisplayName = Guid.NewGuid().ToString(),
                GivenName = Guid.NewGuid().ToString(),
                Surname = Guid.NewGuid().ToString(),
                PostalCode = Guid.NewGuid().ToString(),
                Identities = [new() { SignInType = Guid.NewGuid().ToString() }]
            };

            MockGraphRequestResponse(new UserCollectionResponse { Value = [user] }, Method.GET);

            MockGraphRequestResponse(new PhoneAuthenticationMethodCollectionResponse { Value = [] }, Method.GET);

            // Act
            var result = await _sut.GetIdentityProviderUserAsync(1234);

            // Assert
            result.Should().BeEquivalentTo(user, opts => opts.ExcludingMissingMembers().Excluding(expected => expected.Id));
            result.Id.ToString().Should().BeEquivalentTo(user.Id);
            result.AuthenticationEmail.Should().BeNull();
            result.PhoneNumber.Should().BeNull();
        }


        [TestMethod]
        public async Task GetIdentityProviderUserAsync_UserDoesNotExists_ReturnsNull()
        {
            // Arrange
            MockGraphRequestResponse(new UserCollectionResponse { Value = [] }, Method.GET);

            // Act
            var result = await _sut.GetIdentityProviderUserAsync(1234);

            // Assert
            result.Should().BeNull();
        }

        [TestMethod]
        public async Task BatchCreateUsersAsync_UsersCreationFails_LogsError()
        {
            // Arrange
            var usersToCreate = GetUsersToCreate();
            var userId = Guid.NewGuid();
            var expectedResult = new Dictionary<int, Guid> { { usersToCreate[0].CustomerNumber, userId } };
            var userCreated = new User { Id = userId.ToString() };

            string conflictResponse = "{\"responses\":"
                 + "[{"
                   + "\"id\": \"0DA69895-7D8D-45FD-A728-09F72A7274F7\","
                   + "\"status\":409,"
                   + "\"headers\" : {\"Cache-Control\":\"no-cache\"},"
                   + "\"body\":{\"error\": {\"code\": \"20117\",\"message\": \"An item with this name already exists in this location.\",\"innerError\":{\"request-id\": \"nothing1b13-45cd-new-92be873c5781\",\"date\": \"2019-03-22T23:17:50\"}}}"
                   + "}"
                 + "]}";

            MockBatchGraphResponse(conflictResponse);

            // Act
            var result = await _sut.BatchCreateUsersAsync(usersToCreate);

            // Assert
            result.Should().BeEmpty();
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(l => l == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)));
        }

        [TestMethod]
        public async Task BatchDeleteUsersAsync_UsersDeletionSucceeds_VerifyNoContentIsSent()
        {
            // Arrange
            var userToCreate = GetUsersToCreate();
            var userId = Guid.NewGuid();
            var userCreated = new User { Id = userId.ToString() };

            string noContentResponse = "{\"responses\":"
             + "[{"
               + "\"id\": \"0DA69895-7D8D-45FD-A728-09F72A7274F7\","
               + "\"status\":204,"
               + "\"headers\" : {\"Cache-Control\":\"no-cache\"},"
               + "\"body\":{}"
               + "}"
             + "]}";

            MockBatchGraphResponse(noContentResponse);

            // Act
            await _sut.BatchDeleteUsersAsync([userId]);

            // Assert
            _mockRequestAdapter.Verify(adapter => adapter.SendNoContentAsync(
                 It.Is<RequestInformation>(info => info.HttpMethod == Method.POST),
                 It.IsAny<Dictionary<string, ParsableFactory<IParsable>>>(), It.IsAny<CancellationToken>()));
        }

        private void MockGraphRequestResponse<T>(T response, Method method) where T : IParsable
        {
            _mockRequestAdapter.Setup(adapter => adapter.SendAsync(
                It.Is<RequestInformation>(info => info.HttpMethod == method),
                It.IsAny<ParsableFactory<T>>(),
                It.IsAny<Dictionary<string, ParsableFactory<IParsable>>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response)
            .Verifiable();
        }

        private void MockBatchGraphResponse(string responseJson)
        {
            _mockRequestAdapter.Setup(adapter => adapter.SendNoContentAsync(
                 It.Is<RequestInformation>(info => info.HttpMethod == Method.POST),
                 It.IsAny<Dictionary<string, ParsableFactory<IParsable>>>(), It.IsAny<CancellationToken>()))
             .Returns((RequestInformation info, Dictionary<string, ParsableFactory<IParsable>> errorMappings, CancellationToken _) =>
             {
                 var jsonBody = Encoding.UTF8.GetString(((MemoryStream)info.Content).ToArray());

                 var option = info.RequestOptions.First() as ResponseHandlerOption;
                 var responseMessage = new HttpResponseMessage
                 {
                     StatusCode = HttpStatusCode.Created,
                     Content = new StringContent(responseJson),
                 };
                 option.ResponseHandler.HandleResponseAsync<HttpResponseMessage, object>(responseMessage, errorMappings);

                 return Task.CompletedTask;
             })
             .Verifiable();
        }

        private static List<CreateIdpUserDto> GetUsersToCreate() => [new(123456, "Joe", "Doe", "test@test.com", null, null)];
    }
}
