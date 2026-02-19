using AwesomeAssertions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Services;
using IAM.Domain.Entities;
using Moq;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class MemberServiceTests
    {
        private readonly Mock<IMemberRepository> _mockMemberRepository = new();
        private readonly Mock<IIdentityProviderService> _mockIdentityProviderService = new();
        private readonly Mock<IUserRepository> _mockUserRepository = new();
        private readonly MemberService _sut;

        public MemberServiceTests()
        {
            _sut = new MemberService(_mockMemberRepository.Object, _mockIdentityProviderService.Object, _mockUserRepository.Object);
        }

        [TestMethod]
        public async Task GetMemberAsync_MemberExists_ReturnsMemberDto()
        {
            var memberDto = MemberDto;
            DateTime lastLoginDateTime = DateTime.UtcNow;

            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);

            var result = await _sut.GetMemberAsync(1);

            result.Should().BeOfType<MemberDto>();
            result.Should().BeEquivalentTo(memberDto);
        }

        [TestMethod]
        public async Task GetMemberAsync_MemberDoesNotExist_ReturnsNull()
        {
            Member member = null!;

            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);

            var result = await _sut.GetMemberAsync(1);

            result.Should().BeNull();
        }

        [TestMethod]
        public async Task GetMemberDetailsAsync_MemberExists_ReturnsMemberDto()
        {
            var memberDto = MemberDto;

            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);

            var result = await _sut.GetMemberDetailsAsync(1);

            result.Should().NotBeNull();

            memberDto.User.Id = result.User.Id;

            result.Should().BeOfType<MemberDto>();
            result.Should().BeEquivalentTo(memberDto);
        }

        [TestMethod]
        public async Task GetMemberDetailsAsync_MemberDoesNotExist_ReturnsNull()
        {
            Member member = null!;

            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);

            var result = await _sut.GetMemberDetailsAsync(1);

            result.Should().BeNull();
        }

        [TestMethod]
        public async Task GetAsync_GetMemberByIpdIdAsync_ReturnsMemberDto()
        {
            var memberDto = MemberDto;

            _mockMemberRepository.Setup(s => s.GetByIdpIdAsync(It.IsAny<Guid>())).ReturnsAsync(Member);

            var result = await _sut.GetMemberByIdpIdAsync(new Guid());

            result.Value.Should().BeOfType<MemberDto>();
            result.Value.Should().BeEquivalentTo(memberDto);
        }

        [TestMethod]
        public async Task GetAsync_MemberDoesNotExist_ReturnsResultNotFound()
        {
            Member member = null!;

            _mockMemberRepository.Setup(s => s.GetByIdpIdAsync(It.IsAny<Guid>())).ReturnsAsync(member);

            var result = await _sut.GetMemberByIdpIdAsync(new Guid());

            result.IsSuccess.Should().BeFalse();
            result.IsFailure.Should().BeFalse();
            result.Value.Should().BeNull();
            result.IsNotFound.Should().BeTrue();

        }

        [TestMethod]
        public async Task GetAsync_GetMemberByUniqueIdAsync_ReturnsMemberDto()
        {
            var memberDto = MemberDto;

            _mockMemberRepository.Setup(s => s.GetByUniqueIdAndAppNameAsync(It.IsAny<Guid>(), It.IsAny<string>())).ReturnsAsync(Member);

            var result = await _sut.GetMemberByUniqueIdAsync(new Guid(), "abc");

            result.Value.Should().BeOfType<MemberDto>();
            result.Value.Should().BeEquivalentTo(memberDto);
        }

        [TestMethod]
        public async Task GetAsync_GetMemberByUniqueIdAsync_ReturnsResultNotFound()
        {
            Member member = null!;

            _mockMemberRepository.Setup(s => s.GetByUniqueIdAndAppNameAsync(It.IsAny<Guid>(), It.IsAny<string>())).ReturnsAsync(member);

            var result = await _sut.GetMemberByUniqueIdAsync(new Guid(), "abc");

            result.IsSuccess.Should().BeFalse();
            result.IsFailure.Should().BeFalse();
            result.Value.Should().BeNull();
            result.IsNotFound.Should().BeTrue();
        }

        private static Member Member => new
        (
            123456,
            "John",
            "Smith",
            new DateTime(1997, 1, 1),
            "NX240255C",
            "L2 0YY",
            new UserTest(98765, new Guid("DE00B3D0-CF55-41D4-880A-345D8A156BB0"), 123456, "john@smith.com", "018118055", 1)
        );

        private static MemberDto MemberDto => new MemberDto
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
                Id = 98765,
                IdpObjectId = new Guid("DE00B3D0-CF55-41D4-880A-345D8A156BB0"),
                UserStatusTypeId = 1,
                UserStatus = "Active"
            }
        };

        private class UserTest : User
        {
            public UserTest(int id, Guid idpObjectId, int customerNumber, string email, string? authenticationPhoneNumber, int accountStatusTypeId)
                : base(id, idpObjectId, customerNumber, email, authenticationPhoneNumber, accountStatusTypeId)
            {
                AccountStatusType = new AccountStatusType(accountStatusTypeId);
            }
        }
    }
}
