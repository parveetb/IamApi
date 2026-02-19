using AwesomeAssertions;
using IAM.Api.Controllers.v1._0;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.Members;
using IAM.Common.ResultPattern;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace IAM.UnitTests.Controllers.v1._0
{
    [TestClass]
    public class MemberControllerTests
    {
        private readonly Mock<IMemberService> _mockMemberService = new();
        private readonly Mock<ILogger<MemberController>> _mockLogger = new();
        private readonly MemberController _sut;

        public MemberControllerTests()
        {
            _sut = new MemberController(_mockMemberService.Object, _mockLogger.Object);
        }

        [TestMethod]
        public async Task GetAsync_MemberExists_ReturnsOKResponse()
        {
            _mockMemberService.Setup(s => s.GetMemberDetailsAsync(It.IsAny<long>())).ReturnsAsync(GetMemberDto());

            var result = await _sut.Get(1) as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<MemberDto>();

            var memberResponse = result?.Value as MemberDto;

            memberResponse.Should().NotBeNull();
            memberResponse.Should().BeEquivalentTo(GetMemberDto());
        }

        [TestMethod]
        public async Task GetAsync_MemberDoesNotExists_ReturnsNotFoundResponse()
        {
            MemberDto memberDto = null!;

            _mockMemberService.Setup(s => s.GetMemberAsync(It.IsAny<long>())).ReturnsAsync(memberDto);

            var result = await _sut.Get(1);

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
        public async Task GetAsync_ThrowsException_ReturnsInternalServerErrorResponse()
        {
            _mockMemberService.Setup(s => s.GetMemberDetailsAsync(It.IsAny<long>())).ThrowsAsync(new Exception());

            var result = await _sut.Get(1);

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
        public async Task PutAsync_MemberExistsIsUpdated_ReturnsOKResponse()
        {
            _mockMemberService.Setup(s => s.GetMemberAsync(It.IsAny<long>())).ReturnsAsync(GetMemberDto());

            var result = await _sut.Put(UpdateMemberDto());

            result.Should().NotBeNull();
            result.Should().BeOfType<OkObjectResult>();
        }

        [TestMethod]
        public async Task PutAsync_MemberDoesNotExistIsCreated_ReturnsCreatedResponse()
        {
            MemberDto memberDto = null!;

            _mockMemberService.Setup(s => s.GetMemberAsync(It.IsAny<long>())).ReturnsAsync(memberDto);

            var result = await _sut.Put(UpdateMemberDto());

            result.Should().NotBeNull();
            result.Should().BeOfType<CreatedResult>();
        }

        [TestMethod]
        public async Task PutAsync_ThrowsException_ReturnsInternalServerErrorResponse()
        {
            _mockMemberService.Setup(s => s.GetMemberAsync(It.IsAny<long>())).ThrowsAsync(new Exception());

            var result = await _sut.Put(UpdateMemberDto());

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
        public async Task GetAsync_MemberByUniqueId_ReturnsOKResponse()
        {

            _mockMemberService.Setup(s => s.GetMemberByUniqueIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ReturnsAsync(GetMemberDto());

            var result = await _sut.Get(new Guid(), "nudge") as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<MemberDto>();

            var memberResponse = result?.Value as MemberDto;

            memberResponse.Should().NotBeNull();
            memberResponse.Should().BeEquivalentTo(GetMemberDto());
        }

        [TestMethod]
        public async Task GetAsync_MemberByUniqueId_ReturnsNotFoundResponse()
        {

            _mockMemberService.Setup(s => s.GetMemberByUniqueIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ReturnsAsync(Result<MemberDto>.NotFound);

            var result = await _sut.Get(new Guid(), "nudge");

            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundResult>();

        }

        [TestMethod]
        public async Task GetAsync_MemberByIdpId_ReturnsOKResponse()
        {

            _mockMemberService.Setup(s => s.GetMemberByIdpIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(GetMemberDto());

            var result = await _sut.Get(new Guid()) as ObjectResult;

            result.Should().NotBeNull();
            result?.StatusCode.Should().Be((int)HttpStatusCode.OK);
            result?.Value.Should().BeOfType<MemberDto>();

            var memberResponse = result?.Value as MemberDto;

            memberResponse.Should().NotBeNull();
            memberResponse.Should().BeEquivalentTo(GetMemberDto());
        }

        [TestMethod]
        public async Task GetAsync_MemberByIdpId_ReturnsNotFoundResponse()
        {

            _mockMemberService.Setup(s => s.GetMemberByIdpIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(Result<MemberDto>.NotFound);

            var result = await _sut.Get(new Guid());

            result.Should().NotBeNull();
            result.Should().BeOfType<NotFoundResult>();

        }

        private static MemberDto GetMemberDto()
        {
            return new MemberDto
            {
                CustomerNumber = 123456,
                DateOfBirth = new DateTime(1997, 1, 1),
                FirstName = "John",
                LastName = "Smith",
                NINumber = "NX240255C",
                Postcode = "L2 0YY",
                User = new UserDto
                {
                    AuthenticationPhoneNumber = "018118055",
                    Email = "john@smith.com",
                    Id = 1,
                    IdpObjectId = new Guid("DE00B3D0-CF55-41D4-880A-345D8A156BB0"),
                    UserStatusTypeId = 1
                }
            };
        }

        private static UpsertMemberViewModel UpdateMemberDto() =>
            new()
            {
                CustomerNumber = 142536,
                FirstName = "Foo",
                LastName = "Bar",
                User = new()
                {
                    IdpObjectId = Guid.NewGuid(),
                    Email = "test@test.com",
                    UserStatusTypeId = 1
                }
            };
    }
}
