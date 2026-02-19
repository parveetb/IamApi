using Azure.Core;
using AwesomeAssertions;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Models;
using IAM.Application.Services;
using IAM.Common.Models;
using IAM.Common.ResultPattern;
using IAM.Common.Services;
using IAM.Domain.Entities;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Text;
using System.Text.Json;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class AppToWebServiceTests
    {
        //private readonly Mock<IUniqueIdentifierRepository> _mockUniqueIdentifierRepository = new();
        //private readonly Mock<IMemberRepository> _mockMemberRepository = new();
        //private readonly Mock<IApplicationRepository> _mockApplicationRepository = new();
        private readonly Mock<IDistributedCache> _mockCache = new();
        private readonly Mock<ILogger<AppToWebService>> _mockLogger = new();

        private readonly AppToWebService _sut;

        public AppToWebServiceTests()
        {
            _sut = new AppToWebService(_mockCache.Object, _mockLogger.Object);
        }



        [TestMethod]
        public async Task AddAppToWebRequest_ReturnsAppToWebResponse()
        {
            var applicationDto = AppToWebResponse;

            var result = await _sut.AddRequest(AppToWebDomainModel.IdToken, AppToWebDomainModel.RedirectUri);
            

            var resultValue = result.Value;

            result.IsSuccess.Should().BeTrue();
            result.IsFailure.Should().BeFalse();
            result.IsInProgress.Should().BeFalse();
            result.IsNotFound.Should().BeFalse();

            resultValue.Should().NotBeNull();
            resultValue.Should().BeOfType<AppToWebResponse>();
            resultValue.Id.Should().NotBeEmpty();
            resultValue.Checksum.Should().NotBeNullOrEmpty();
        }

        [TestMethod]
        public async Task GetAppToWebRequest_DetailsMatch_ReturnsAppToWebDomainModel()
        {
            var cacheKey = $"IAM:AppToWeb:{RequestId}";
            _mockCache.Setup(s => s.GetAsync(cacheKey, new CancellationToken())).ReturnsAsync(CacheBytes);

            var result = await _sut.GetRequest(RequestId, AppToWebResponse.Value.Checksum);

            var resultValue = result.Value;

            result.Should().NotBeNull();
            result.Should().BeOfType<Result<AppToWebDomainModel>>();
            result.IsSuccess.Should().BeTrue(); 
            result.IsFailure.Should().BeFalse(); 
            result.IsInProgress.Should().BeFalse();

            resultValue.Salt.Should().BeNull();
            resultValue.IdToken.Should().Be(AppToWebDomainModel.IdToken);
            resultValue.RedirectUri.Should().Be(AppToWebDomainModel.RedirectUri);
        }

        [TestMethod]
        public async Task GetAppToWebRequest_DetailsNotMatch_ReturnsNotFound()
        {
            var result = await _sut.GetRequest(RequestId, AppToWebResponse.Value.Checksum);
            result.Should().NotBeNull();
            result.IsFailure.Should().BeFalse();
            result.IsInProgress.Should().BeFalse();
            result.IsNotFound.Should().BeTrue();
            result.Value.Should().BeNull();
            
        }

        [TestMethod]
        public async Task GetAppToWebRequest_InvalidCheckSum_ReturnsNotFound()
        {

            var cacheKey = $"IAM:AppToWeb:{RequestId}";
            _mockCache.Setup(s => s.GetAsync(cacheKey, new CancellationToken())).ReturnsAsync(CacheBytes);

            var result = await _sut.GetRequest(RequestId, "randomstring");
            
            result.Should().NotBeNull();
            result.IsFailure.Should().BeTrue();
            result.IsInProgress.Should().BeFalse();
            result.IsNotFound.Should().BeFalse();
            result.Value.Should().BeNull();
            result.Error.Should().NotBeNull();
            result.Error.Code.Should().BeOfType<string>();
            result.Error.Code.Should().NotBeNullOrEmpty();
            result.Error.Description.Should().BeOfType<string>();
            result.Error.Description.Should().NotBeNullOrEmpty();
        }
        
        private static Result<AppToWebResponse> AppToWebResponse => new AppToWebResponse
        {
            Id = Guid.NewGuid(),
            Checksum = "7f1227988ec896562385336ca272680a7f29051101ac98f821f29b73725f08f8",
        };

        private static AppToWebDomainModel AppToWebDomainModel => new AppToWebDomainModel
        {
            IdToken = "token",
            RedirectUri = "https://example.com",
            Salt = "salt123"
        };

        private static Byte[] CacheBytes()
        {
            var valueStr = JsonSerializer.Serialize(AppToWebDomainModel);
            var valueByte = Encoding.UTF8.GetBytes(valueStr);

            return valueByte;
        }

        private static Guid RequestId => Guid.Parse("4fbf2fc4-b9ee-4fc7-8962-8f5c6ae0eed6");

    }
}
