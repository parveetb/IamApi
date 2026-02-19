using System.Net;
using AwesomeAssertions;
using IAM.Api.Controllers.v1._0;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Common.ResultPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IAM.UnitTests.Controllers.v1._0
{
    [TestClass]
    public class ApplicationControllerTests
    {
        private readonly Mock<IApplicationService> _mockApplicationService = new();
        private readonly Mock<IConsentVersionService> _mockConsentVersionService = new();
        private readonly Mock<ILogger<ApplicationController>> _mockLogger = new();
        private readonly ApplicationController _sut;

        public ApplicationControllerTests()
        {
            _sut = new ApplicationController(_mockApplicationService.Object, _mockConsentVersionService.Object,
                _mockLogger.Object);
        }

        [TestMethod]
        public async Task Get_MultipleApplicationsExist_ReturnListOfApplicationDto()
        {
            _mockApplicationService.Setup(s => s.GetAllAsync()).ReturnsAsync(ApplicationDtos);

            var result = await _sut.Get() as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<List<ApplicationDto>>();

            var applicationsResponse = result?.Value as List<ApplicationDto>;
            
            applicationsResponse.Should().NotBeNull();
            applicationsResponse.Should().BeEquivalentTo(ApplicationDtos);
        }

        [TestMethod]
        public async Task Get_ApplicationExists_ReturnsApplicationDto()
        {
            var applicationDto = new ApplicationDto { ExternalId = "123456", Name = "PensionLab", Id = 1 };

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(applicationDto);

            var result = await _sut.Get("AppA") as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<ApplicationDto>();

            var applicationResponse = result?.Value as ApplicationDto;
            
            applicationResponse.Should().NotBeNull();
            applicationResponse.Should().BeEquivalentTo(applicationDto);
        }

        [TestMethod]
        public async Task Get_ApplicationDoesNotExist_ReturnsNotFoundResponse()
        {
            Result<ApplicationDto> appResult = new NotFound();

            _mockApplicationService.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(appResult);

            var result = await _sut.Get("AppaA");

            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundResult>();

            _mockLogger.Verify(
                x => x.Log(
                    It.Is<LogLevel>(l => l == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)), Times.Once);
        }

        [TestMethod]
        public async Task Post_ApplicationIsCreated_ReturnsCreatedResponse()
        {
            var createApplicationDto = new CreateApplicationDto { Name = "AppA", ExternalId = "123" };

            _mockApplicationService.Setup(s => s.CreateApplicationAsync(It.IsAny<CreateApplicationDto>())).ReturnsAsync(new ApplicationDto());

            var result = await _sut.Post(createApplicationDto);

            result.Should().NotBeNull();
            result.Should().BeOfType<CreatedResult>();
        }

        [TestMethod]
        public async Task Post_ApplicationIsNotCreated_ReturnsConflictResponse()
        {
            CreateApplicationDto createApplicationDto = null!;

            _mockApplicationService.Setup(s => s.CreateApplicationAsync(It.IsAny<CreateApplicationDto>())).ThrowsAsync(new ApplicationExistsException(string.Empty));

            var result = await _sut.Post(createApplicationDto);

            result.Should().NotBeNull();
            result.Should().BeOfType<ConflictResult>();

            _mockLogger.Verify(
                x => x.Log(
                    It.Is<LogLevel>(l => l == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)), Times.Once);
        }

        private static List<ApplicationDto> ApplicationDtos => new List<ApplicationDto>
        {
            new ApplicationDto { Name = "AppA", ExternalId = "123", Id = 1 },
            new ApplicationDto { Name = "AppB", ExternalId = "456", Id = 2 },
            new ApplicationDto { Name = "AppC", ExternalId = "789", Id = 3 }
        };
    }
}
