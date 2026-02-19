using AwesomeAssertions;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.IdentityProvider;
using IAM.Application.Models.MembersApi;
using IAM.Application.Services;
using IAM.Common.ResultPattern;
using IAM.Domain.Entities;
using Moq;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class ConsentServiceTests
    {
        private readonly Mock<IProvisioningServiceFactory> _mockNudgeIntegrationService = new();
        private readonly Mock<IMemberApiService> _mockMemberApiService = new();
        private readonly Mock<IIdentityProviderService> _mockIdentityProviderService = new();
        private readonly Mock<IApplicationService> _mockApplicationService = new();
        private readonly Mock<IUserApplicationConsentRepository> _mockUserApplicationConsentRepository = new();
        private readonly Mock<IUserRepository> _mockUserRepository = new();
        private readonly Mock<IMemberRepository> _mockMemberRepository = new();
        private readonly Mock<IUniqueIdentifierRepository> _mockUniqueIdentifierRepository = new();
        private readonly Mock<IConsentVersionRepository> _mockConsentVersionRepository = new();
        private readonly ConsentService _sut;

        public ConsentServiceTests()
        {
            _sut = new ConsentService(_mockNudgeIntegrationService.Object, _mockMemberApiService.Object,
                _mockIdentityProviderService.Object, _mockApplicationService.Object, _mockUserApplicationConsentRepository.Object,
                _mockUserRepository.Object, _mockMemberRepository.Object, _mockUniqueIdentifierRepository.Object,
                _mockConsentVersionRepository.Object);
        }

        [TestMethod]
        public async Task GetConsentServerAuthAsync_ApplicationDoesNotExist_ThrowsApplicationNotFoundException()
        {
            var result = new NotFound();

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(result);

            Func<Task> act = async () => await Task.Run(() => _sut.GetConsentAndUniqueIdAsync(123456, "App"));

            await act.Should().ThrowAsync<ApplicationNotFoundException>();
        }

        [TestMethod]
        public async Task GetConsentServerAuthAsync_MemberDoesNotExist_ThrowsMemberNotFoundException()
        {
            Member member = null!;

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);

            Func<Task> act = async () => await Task.Run(() => _sut.GetConsentAndUniqueIdAsync(123456, "App"));

            await act.Should().ThrowAsync<MemberNotFoundException>();
        }

        [TestMethod]
        public async Task GetConsentServerAuthAsync_ConsentVersionDoesNotExist_ThrowsConsentVersionNotFoundException()
        {
            ConsentVersion consentVersion = null!;

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>()))
                .ReturnsAsync(consentVersion);

            Func<Task> act = async () => await Task.Run(() => _sut.GetConsentAndUniqueIdAsync(123456, "App"));

            await act.Should().ThrowAsync<ConsentVersionNotFoundException>();
        }

        [TestMethod]
        public async Task GetConsentServerAuthAsync_ConsentDoesNotExist_ReturnsFalseConsentDto()
        {
            var consent = new ConsentDto { IsConsented = false };
            UserConsent userApplicationConsent = null!;

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUserApplicationConsentRepository.Setup(s => s.GetByUserIdAndConsentVersionAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(userApplicationConsent);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>()))
                .ReturnsAsync(ConsentVersion);

            var result = await _sut.GetConsentAndUniqueIdAsync(123456, "App");

            result.Should().BeOfType<ConsentDto>();
            result.Should().BeEquivalentTo(consent);
        }

        [TestMethod]
        public async Task GetConsentServerAuthAsync_ConsentExists_ReturnsTrueConsentDto()
        {
            var consent = new ConsentDto { IsConsented = true, ConsentedDate = new DateTimeOffset() };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUserApplicationConsentRepository.Setup(s => s.GetByUserIdAndConsentVersionAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(UserApplicationConsent);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>()))
                .ReturnsAsync(ConsentVersion);

            var result = await _sut.GetConsentAndUniqueIdAsync(123456, "App");

            result.Should().BeOfType<ConsentDto>();
            result.Should().BeEquivalentTo(consent);
        }

        [TestMethod]
        public async Task GetConsentAsync_ApplicationDoesNotExist_ThrowsApplicationNotFoundException()
        {
            var result = new NotFound();

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(result);

            Func<Task> act = async () => await Task.Run(() => _sut.GetConsentAsync(123456, "App"));

            await act.Should().ThrowAsync<ApplicationNotFoundException>();
        }

        [TestMethod]
        public async Task GetConsentAsync_MemberDoesNotExist_ThrowsMemberNotFoundException()
        {
            Member member = null!;

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);

            Func<Task> act = async () => await Task.Run(() => _sut.GetConsentAsync(123456, "App"));

            await act.Should().ThrowAsync<MemberNotFoundException>();
        }

        [TestMethod]
        public async Task GetConsentAsync_ConsentVersionDoesNotExist_ThrowsConsentVersionNotFoundException()
        {
            ConsentVersion consentVersion = null!;
            ApplicationDto application = new() { ConsentVersions = [] };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>())).ReturnsAsync(consentVersion);

            Func<Task> act = async () => await Task.Run(() => _sut.GetConsentAsync(123456, "App"));

            await act.Should().ThrowAsync<ConsentVersionNotFoundException>();
        }

        [TestMethod]
        public async Task GetConsentAsync_ConsentDoesNotExist_ReturnsFalseConsentDto()
        {
            var consent = new ConsentDto { IsConsented = false };
            UserConsent userApplicationConsent = null!;

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUserApplicationConsentRepository.Setup(s => s.GetByUserIdAndConsentVersionAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(userApplicationConsent);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>()))
                .ReturnsAsync(ConsentVersion);

            var result = await _sut.GetConsentAsync(123456, "App");

            result.Should().BeOfType<ConsentDto>();
            result.Should().BeEquivalentTo(consent);
        }

        [TestMethod]
        public async Task GetConsentAsync_ConsentExists_ReturnsTrueConsentDto()
        {
            var consent = new ConsentDto { IsConsented = true, ConsentedDate = DateTime.MinValue };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUserApplicationConsentRepository.Setup(s => s.GetByUserIdAndConsentVersionAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(UserApplicationConsent);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>()))
                .ReturnsAsync(ConsentVersion);

            var result = await _sut.GetConsentAsync(123456, "App");

            result.Should().BeOfType<ConsentDto>();
            result.Should().BeEquivalentTo(consent);
        }

        [TestMethod]
        public async Task AddConsentAsync_ApplicationDoesNotExist_ThrowsApplicationNotFoundException()
        {
            var result = new NotFound();

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(result);

            Func<Task> act = async () => await Task.Run(() => _sut.AddConsentAsync(123456, "App", true));

            await act.Should().ThrowAsync<ApplicationNotFoundException>();
        }

        [TestMethod]
        public async Task AddConsentAsync_MemberDoesNotExistAndFailedToRetrieveUserData_ThrowsNotFoundException()
        {
            Member member = null!;
            IdentityDto identityDto = null!;

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);
            _mockIdentityProviderService.Setup(s => s.GetIdentityProviderUserAsync(It.IsAny<long>())).ReturnsAsync(identityDto);

            Func<Task> act = async () => await Task.Run(() => _sut.AddConsentAsync(123456, "App", true));

            await act.Should().ThrowAsync<NotFoundException>();
        }

        [TestMethod]
        public async Task AddConsentAsync_MemberDoesNotExistAndFailedToCreateUser_ThrowsException()
        {
            User user = null!;
            var memberApiDto = new MemberApiDto { Person = new PersonDto { Forename = "John", Surname = "Smith" } };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync((Member?)null);
            _mockIdentityProviderService.Setup(s => s.GetIdentityProviderUserAsync(It.IsAny<long>())).ReturnsAsync(new IdentityDto());
            _mockMemberApiService.Setup(s => s.GetMemberAsync(It.IsAny<long>())).ReturnsAsync(memberApiDto);
            _mockMemberRepository.Setup(s => s.CreateAsync(It.IsAny<Member>())).ReturnsAsync(Member);
            _mockUserRepository.Setup(s => s.CreateAsync(It.IsAny<User>())).ReturnsAsync(user);

            Func<Task> act = async () => await Task.Run(() => _sut.AddConsentAsync(123456, "App", true));

            await act.Should().ThrowAsync<Exception>().WithMessage("Failed to create user in IAM db");
        }

        [TestMethod]
        public async Task AddConsentAsync_MemberDoesNotExistAndFailedToCreateMember_ThrowsException()
        {
            Member member = null!;
            var user = new User(new Guid("5fc28ad7-ee56-4496-89f7-e659da9f32a6"), 234564223, "john@email.com", null);
            var memberApiDto = new MemberApiDto { Person = new PersonDto { Forename = "John", Surname = "Smith" } };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new ApplicationDto());
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);
            _mockIdentityProviderService.Setup(s => s.GetIdentityProviderUserAsync(It.IsAny<long>())).ReturnsAsync(new IdentityDto());
            _mockMemberApiService.Setup(s => s.GetMemberAsync(It.IsAny<long>())).ReturnsAsync(memberApiDto);
            _mockUserRepository.Setup(s => s.CreateAsync(It.IsAny<User>())).ReturnsAsync(user);
            _mockMemberRepository.Setup(s => s.CreateAsync(It.IsAny<Member>())).ReturnsAsync(member);

            Func<Task> act = async () => await Task.Run(() => _sut.AddConsentAsync(123456, "App", true));

            await act.Should().ThrowAsync<Exception>().WithMessage("Failed to create member in IAM db");
        }

        [TestMethod]
        public async Task AddConsentAsync_MemberHasNoConsentUserConsentNotCreated_ThrowsException()
        {
            UserConsent userApplicationConsent = null!;
            var memberApiDto = new MemberApiDto { Person = new PersonDto { Forename = "John", Surname = "Smith" } };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUserApplicationConsentRepository.Setup(s => s.GetByUserIdAndConsentVersionAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(userApplicationConsent);
            _mockUserApplicationConsentRepository.Setup(s => s.CreateAsync(It.IsAny<UserConsent>()))
                .ReturnsAsync(userApplicationConsent);
            _mockConsentVersionRepository.Setup(s => s.GetCurrentConsentVersionAsync(It.IsAny<int>()))
                .ReturnsAsync(ConsentVersion);

            Func<Task> act = async () => await Task.Run(() => _sut.AddConsentAsync(123456, "App", false));

            await act.Should().ThrowAsync<Exception>().WithMessage($"Could not create consent for Member, customerNmber: {Member.CustomerNumber}");
        }

        private static Member Member => new(123456, "John", "Smith", null, null, null, new User(748596, Guid.NewGuid(), 123456, "test@test.com", null, 1));

        private static UserConsent UserApplicationConsent => new(1, 1);

        private readonly ApplicationDto Application = new() { Id = 9876, ConsentVersions = [new() { Id = 7654, ActivationDate = DateTime.Now.AddDays(-1) }] };

        private static readonly ConsentVersion ConsentVersion = new ConsentVersion(1, 1.0m, DateTime.Today);
    }
}
