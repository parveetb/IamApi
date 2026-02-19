using Azure;
using AwesomeAssertions;
using IAM.Api.Controllers.v1._0;
using IAM.Api.Models;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Net;
using System.Security.Claims;

namespace IAM.UnitTests.Controllers.v1._0
{
    [TestClass]
    public class ConsentControllerTests : ClaimsPrincipal
    {
        private readonly Mock<IConsentService> _mockConsentService = new();
        private readonly Mock<ILogger<ConsentController>> _mockLogger = new();
        private readonly Mock<ClaimsPrincipal> _mockClaimsPrincipal = new();
        private readonly ConsentController _sut;

        public ConsentControllerTests()
        {
            _sut = new ConsentController(_mockConsentService.Object, _mockLogger.Object);

            _mockClaimsPrincipal.Setup(x => x.Identity.IsAuthenticated).Returns(true);
            _mockClaimsPrincipal.Setup(x => x.FindFirst(ClaimTypes.NameIdentifier)).Returns(new Claim(ClaimTypes.NameIdentifier, "123456"));

            _sut.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = _mockClaimsPrincipal.Object
                }
            };
        }

        [TestMethod]
        public async Task Get_ServerAuth_MemberHasConsent_ReturnsOkResponse()
        {
            var consent = new ConsentDto { IsConsented = true, UniqueIdentifier = new Guid("B7CDD01A-8DB4-4DE3-A2AD-DE2F5A4C7781") };

            _mockConsentService.Setup(s => s.GetConsentAndUniqueIdAsync(It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(consent);

            var result = await _sut.Get("PensionLab", 123456) as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<ConsentDto>();

            var memberResponse = result?.Value as ConsentDto;

            memberResponse.Should().NotBeNull();
            memberResponse.Should().BeEquivalentTo(consent);
        }

        [TestMethod]
        public async Task Get_ServerAuth_MemberDoesNotExist_ReturnsNotFoundResponse()
        {
            _mockConsentService.Setup(s => s.GetConsentAndUniqueIdAsync(It.IsAny<int>(), It.IsAny<string>()))
                .ThrowsAsync(new MemberNotFoundException());

            var result = await _sut.Get("PensionLab", 123456);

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
        public async Task Get_ServerAuth_ApplicationDoesNotExist_ReturnsNotFoundResponse()
        {
            _mockConsentService.Setup(s => s.GetConsentAndUniqueIdAsync(It.IsAny<int>(), It.IsAny<string>()))
                .ThrowsAsync(new ApplicationNotFoundException());

            var result = await _sut.Get("PensionLab", 123456);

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
        public async Task Get_UserAuth_MemberHasConsent_ReturnsOkResponse()
        {
            var consent = new ConsentDto { IsConsented = true, UniqueIdentifier = new Guid("B7CDD01A-8DB4-4DE3-A2AD-DE2F5A4C7781") };

            _mockConsentService.Setup(s => s.GetConsentAsync(It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(consent);

            var result = await _sut.Get("PensionLab") as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<ConsentDto>();

            var memberResponse = result?.Value as ConsentDto;

            memberResponse.Should().NotBeNull();
            memberResponse.Should().BeEquivalentTo(consent);
        }

        [TestMethod]
        public async Task Get_UserAuth_MemberDoesNotExist_ReturnsNotFoundResponse()
        {
            var consent = new ConsentDto { IsConsented = false };
            
            _mockConsentService.Setup(s => s.GetConsentAsync(It.IsAny<int>(), It.IsAny<string>()))
                .ThrowsAsync(new MemberNotFoundException());

            var result = await _sut.Get("PensionLab") as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<ConsentDto>();

            var memberResponse = result?.Value as ConsentDto;

            memberResponse.Should().NotBeNull();
            memberResponse.Should().BeEquivalentTo(consent);

            _mockLogger.Verify(
                x => x.Log(
                    It.Is<LogLevel>(l => l == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)), Times.Once);
        }

        [TestMethod]
        public async Task Get_UserAuth_ApplicationDoesNotExist_ReturnsNotFoundResponse()
        {
            _mockConsentService.Setup(s => s.GetConsentAsync(It.IsAny<int>(), It.IsAny<string>()))
                .ThrowsAsync(new ApplicationNotFoundException());

            var result = await _sut.Get("PensionLab");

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
        public async Task Post_UserAuth_ConsentIsSavedWithoutError_ReturnsCreatedResponse()
        {
            _mockConsentService.Setup(s => s.AddConsentAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .Returns(Task.FromResult(default(object)));

            var result = await _sut.Post("PensionLab");

            result.Should().NotBeNull();
            result.Should().BeOfType<CreatedResult>();
        }

        [TestMethod]
        public async Task Post_UserAuth_ApplicationDoesNotExist_ReturnsNotFoundResponse()
        {
            _mockConsentService.Setup(s => s.AddConsentAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .ThrowsAsync(new ApplicationNotFoundException());

            var result = await _sut.Post("PensionLab");

            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundResult>();
        }

        [TestMethod]
        public async Task Post_ServerAuth_ConsentIsSavedWithoutError_ReturnsCreatedResponse()
        {
            _mockConsentService.Setup(s => s.AddConsentAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .Returns(Task.FromResult(default(object)));

            var result = await _sut.Post(new AddConsentViewModel());

            result.Should().NotBeNull();
            result.Should().BeOfType<CreatedResult>();
        }

        [TestMethod]
        public async Task Post_ServerAuth_ApplicationDoesNotExist_ReturnsNotFoundResponse()
        {
            _mockConsentService.Setup(s => s.AddConsentAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .ThrowsAsync(new ApplicationNotFoundException());

            var result = await _sut.Post(new AddConsentViewModel());

            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundODataResult>();

            var response = result as NotFoundODataResult;

            response?.Error.Message.Should().BeEquivalentTo("Application not found");
        }

        [TestMethod]
        public async Task Post_ServerAuth_MemberDoesNotExist_ReturnsNotFoundResponse()
        {
            _mockConsentService.Setup(s => s.AddConsentAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
                .ThrowsAsync(new NotFoundException());

            var result = await _sut.Post(new AddConsentViewModel());

            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundODataResult>();

            var response = result as NotFoundODataResult;

            response?.Error.Message.Should().BeEquivalentTo("User not found");
        }
    }
}
