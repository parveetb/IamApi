using System.Net;
using System.Net.Http;
using AwesomeAssertions;
using IAM.Api.Controllers.v1._0;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Common.Interfaces;
using IAM.Common.Models;
using IAM.Common.ResultPattern;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IAM.UnitTests.Controllers.v1._0
{
    [TestClass]
    public class ApptoWebApiControllerTests
    {
        private readonly Mock<IAppToWebService> _mockAppToWebService = new();
        private readonly Mock<ILogger<AppToWebController>> _mockLogger = new();
        private readonly AppToWebController controller;
        private readonly Mock<IHttpContextAccessor> _httpContext;


        public ApptoWebApiControllerTests()
        {
            controller = new AppToWebController(_mockLogger.Object, _mockAppToWebService.Object);
            controller.ControllerContext = new ControllerContext();
            controller.ControllerContext.HttpContext = new DefaultHttpContext();
            controller.ControllerContext.HttpContext.Request.Headers.Authorization = "Bearer token";



            _httpContext = new Mock<IHttpContextAccessor>();
        }

        [TestMethod]
        public async Task Post_CreateAppToWebRequest_ReturnsCreatedResponse()
        {
            _mockAppToWebService.Setup(s => s.AddRequest("token","https://example.com")).ReturnsAsync(AppToWebResponse);
            
            
            var result = await controller.Post(AppToWebRequest) as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<AppToWebResponse>();

            var applicationsResponse = result?.Value as AppToWebResponse;
            
            applicationsResponse.Should().NotBeNull();
            applicationsResponse.Should().BeEquivalentTo(AppToWebResponse.Value);
        }

        
        private static Result<AppToWebResponse> AppToWebResponse => new AppToWebResponse
        {
            Id = Guid.Parse("c0d8e0c2-33fc-4e34-ab37-4141b0d38891"),
            Checksum = "checksum123"
        };

        private static CreateAppToWebDto AppToWebRequest => new CreateAppToWebDto()
        {
            RedirectUri = "https://example.com"
        };
        
    }
}
