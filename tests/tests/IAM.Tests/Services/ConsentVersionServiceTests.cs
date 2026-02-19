using AwesomeAssertions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Models;
using IAM.Application.Services;
using IAM.Domain.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class ConsentVersionServiceTests
    {
        private readonly Mock<IConsentVersionRepository> _mockConsentVersionRepository = new();
        private readonly Mock<IApplicationRepository> _mockApplicationRepository = new();
        private readonly ConsentVersionService _sut;

        public ConsentVersionServiceTests()
        {
            _sut = new ConsentVersionService(_mockConsentVersionRepository.Object, _mockApplicationRepository.Object);
        }

        [TestMethod]
        public async Task CreateConsentVersionAsync_SuccessfulCreation_RunsOnce()
        {
            _mockConsentVersionRepository.Setup(s => s.AddAsync(It.IsAny<ConsentVersion>())).Returns(Task.FromResult(default(object)));

            await _sut.CreateConsentVersionAsync(new ConsentVersionDto());

            _mockConsentVersionRepository.Verify(x => x.AddAsync(It.IsAny<ConsentVersion>()), Times.Once);
        }
    }
}
