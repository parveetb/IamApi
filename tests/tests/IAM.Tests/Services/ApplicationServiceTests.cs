using AwesomeAssertions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Services;
using IAM.Common.ResultPattern;
using Moq;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class ApplicationServiceTests
    {
        private readonly Mock<IApplicationRepository> _mockApplicationRepository = new();
        private readonly Mock<IConsentVersionService> _mockConsentVersionService = new();
        private readonly ApplicationService _sut;

        public ApplicationServiceTests()
        {
            _sut = new ApplicationService(_mockApplicationRepository.Object, _mockConsentVersionService.Object);
        }

        [TestMethod]
        public async Task GetAllAsync_MultipleApplicationsExist_ReturnListOfApplicationDtos()
        {
            _mockApplicationRepository.Setup(s => s.GetAllAsync()).ReturnsAsync(Applications);

            var result = await _sut.GetAllAsync();

            result.Should().BeEquivalentTo(ApplicationDtos);
        }

        [TestMethod]
        public async Task GetByIdAsync_ApplicationExists_ReturnsApplicationDto()
        {
            _mockApplicationRepository.Setup(s => s.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(Application);

            var result = await _sut.GetByIdAsync(1);

            result.Should().BeEquivalentTo(ApplicationDto);
        }

        [TestMethod]
        public async Task GetByIdAsync_ApplicationDoesNotExist_ReturnsNull()
        {
            IAM.Domain.Entities.Application application = null!;

            _mockApplicationRepository.Setup(s => s.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(application);

            var result = await _sut.GetByIdAsync(1);
            result.IsNotFound.Should().BeTrue();

            result.Value.Should().BeNull();
        }

        [TestMethod]
        public async Task GetByNameAsync_ApplicationExists_ReturnsApplicationDto()
        {
            _mockApplicationRepository.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);

            var result = await _sut.GetByNameAsync("PensionLab");

            result.Should().BeEquivalentTo(ApplicationDto);
        }

        [TestMethod]
        public async Task GetByNameAsync_ApplicationDoesNotExist_ReturnsNull()
        {
            IAM.Domain.Entities.Application application = null!;

            _mockApplicationRepository.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(application);

            var result = await _sut.GetByNameAsync("PensionLab");

            result.IsNotFound.Should().BeTrue();
            result.Value.Should().BeNull();
        }

        [TestMethod]
        public async Task CreateApplicationAsync_CreateApplicationDtoIsNull_ThrowsArgumentNullException()
        {
            CreateApplicationDto createApplicationDto = null!;

            Func<Task> act = async () => await Task.Run(() => _sut.CreateApplicationAsync(createApplicationDto));

            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [TestMethod]
        public async Task CreateApplicationAsync_SavesApplication_ReturnsApplicationDto()
        {
            var applicationDto = ApplicationDto;

            _mockApplicationRepository.Setup(s => s.AddAsync(It.IsAny<IAM.Domain.Entities.Application>())).ReturnsAsync(Application);
            _mockConsentVersionService.Setup(s => s.CreateConsentVersionAsync(It.IsAny<ConsentVersionDto>()))
                .Returns(Task.FromResult(default(object)));

            var result = await _sut.CreateApplicationAsync(CreateApplicationDto);
            var resultApp = result.Value;

            result.IsSuccess.Should().BeTrue();

            resultApp.Should().NotBeNull();
            resultApp.Should().BeOfType<ApplicationDto>();
            resultApp.Should().BeEquivalentTo(ApplicationDto.Value);

            _mockConsentVersionService.Verify(x => x.CreateConsentVersionAsync(It.IsAny<ConsentVersionDto>()), Times.Once);
        }

        private static IAM.Domain.Entities.Application Application => new(1, "PensionLab", "123456", null);

        private static Result<ApplicationDto> ApplicationDto => new ApplicationDto
        {
            ExternalId = "123456",
            Name = "PensionLab",
            Id = 1
        };

        private static CreateApplicationDto CreateApplicationDto => new CreateApplicationDto
        {
            ExternalId = "123456",
            Name = "PensionLab",
        };

        private static List<IAM.Domain.Entities.Application> Applications => new List<IAM.Domain.Entities.Application>
        {
            new(1,"AppA", "123", null),
            new(2,"AppB", "456", null),
            new(3,"AppC", "789", null),
        };

        private static Result<List<ApplicationDto>> ApplicationDtos => new List<ApplicationDto>
        {
            new ApplicationDto { Name = "AppA", ExternalId = "123", Id = 1 },
            new ApplicationDto { Name = "AppB", ExternalId = "456", Id = 2 },
            new ApplicationDto { Name = "AppC", ExternalId = "789", Id = 3 }
        };
    }
}
