using AwesomeAssertions;
using IAM.Api.Controllers.v1._0;
using IAM.Api.Models;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IAM.UnitTests.Controllers.v1._0
{
    [TestClass]
    public class UniqueIdentifierControllerTests
    {
        private readonly Mock<IUniqueIdentifierService> _mockUniqueIdentifierService = new();
        private readonly Mock<ILogger<UniqueIdentifierController>> _mockLogger = new();
        private readonly UniqueIdentifierController _sut;

        public UniqueIdentifierControllerTests()
        {
            _sut = new UniqueIdentifierController(_mockUniqueIdentifierService.Object, _mockLogger.Object);
        }

        [TestMethod]
        public async Task Put_ThrowsApplicationNotFoundException_ReturnsNotFoundResponse()
        {
            _mockUniqueIdentifierService.Setup(s => s.UpsertAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Guid>())).ThrowsAsync(new ApplicationNotFoundException());

            var result = await _sut.Put(123456, new AddUniqueIdViewModel());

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
        public async Task Put_ThrowsMemberNotFoundException_ReturnsNotFoundResponse()
        {
            _mockUniqueIdentifierService.Setup(s => s.UpsertAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Guid>())).ThrowsAsync(new MemberNotFoundException());

            var result = await _sut.Put(123456, new AddUniqueIdViewModel());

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
        public async Task Put_ThrowsException_ReturnsInternalServerErrorResponse()
        {
            _mockUniqueIdentifierService.Setup(s => s.UpsertAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Guid>())).ThrowsAsync(new Exception());

            var result = await _sut.Put(123456, new AddUniqueIdViewModel());

            result.Should().NotBeNull();
            result.Should().BeOfType<StatusCodeResult>().Which.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);

            _mockLogger.Verify(
                x => x.Log(
                    It.Is<LogLevel>(l => l == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)), Times.Once);
        }

        [TestMethod]
        public async Task Put_EntityIsUpdated_ReturnsCreatedResponse()
        {
            _mockUniqueIdentifierService.Setup(s => s.UpsertAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(false);

            var result = await _sut.Put(123456, new AddUniqueIdViewModel());

            result.Should().NotBeNull();
            result.Should().BeOfType<CreatedResult>();
        }

        [TestMethod]
        public async Task Put_EntityIsCreated_ReturnsNoContentResponse()
        {
            _mockUniqueIdentifierService.Setup(s => s.UpsertAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(true);

            var result = await _sut.Put(123456, new AddUniqueIdViewModel());

            result.Should().NotBeNull();
            result.Should().BeOfType<NoContentResult>();
        }
    }
}
