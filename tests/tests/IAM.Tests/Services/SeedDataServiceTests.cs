using AwesomeAssertions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.IdentityProvider;
using IAM.Application.Services;
using IAM.Domain.Entities;
using Moq;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class SeedDataServiceTests
    {
        private readonly Mock<IMemberRepository> _memberRepositoryMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IIdentityProviderService> _identityProviderServiceMock = new();
        private readonly SeedDataService _sut;

        public SeedDataServiceTests() => _sut = new SeedDataService(_memberRepositoryMock.Object, _userRepositoryMock.Object, _identityProviderServiceMock.Object);

        [TestMethod]
        public async Task BatchCreateUsersAsync_MembersDoNotExist_ReturnsSuccessResult()
        {
            // Arrange
            var memberToCreate = GetMembersToCreate();
            var idpUserIds = new Dictionary<int, Guid> { { memberToCreate[0].CustomerNumber, Guid.NewGuid() } };

            _identityProviderServiceMock.Setup(service => service.BatchCreateUsersAsync(It.IsAny<IEnumerable<CreateIdpUserDto>>()))
                .ReturnsAsync(idpUserIds)
                .Verifiable();
            _memberRepositoryMock.Setup(repo => repo.BatchCreateAsync(It.IsAny<IEnumerable<Member>>())).Verifiable();

            // Act
            var result = await _sut.BatchCreateMembersAsync(memberToCreate);

            // Assert
            result.IsSuccess.Should().BeTrue();

            _identityProviderServiceMock.Verify();
            _identityProviderServiceMock.VerifyNoOtherCalls();

            _memberRepositoryMock.Verify();
            _memberRepositoryMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        public async Task BatchCreateUsersAsync_IdpUsersCreationFails_ReturnsFailureResult()
        {
            // Arrange
            var memberToCreate = GetMembersToCreate();

            _identityProviderServiceMock.Setup(service => service.BatchCreateUsersAsync(It.IsAny<IEnumerable<CreateIdpUserDto>>()))
                .ReturnsAsync(new Dictionary<int, Guid>())
                .Verifiable();
            _memberRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<Member>())).Verifiable();

            // Act
            var result = await _sut.BatchCreateMembersAsync(memberToCreate);

            // Assert
            result.IsFailure.Should().BeTrue();

            _identityProviderServiceMock.Verify();
            _identityProviderServiceMock.VerifyNoOtherCalls();

            _memberRepositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<Member>()), Times.Never);
            _memberRepositoryMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        public async Task BatchCreateUsersAsync_MembersCreationFails_RollsbackIdpUsersCreated()
        {
            // Arrange
            var memberToCreate = GetMembersToCreate();
            var idpUserIds = new Dictionary<int, Guid> { { memberToCreate[0].CustomerNumber, Guid.NewGuid() } };

            _identityProviderServiceMock.Setup(service => service.BatchCreateUsersAsync(It.IsAny<IEnumerable<CreateIdpUserDto>>()))
                .ReturnsAsync(idpUserIds)
                .Verifiable();
            _identityProviderServiceMock.Setup(service => service.BatchDeleteUsersAsync(It.IsAny<IEnumerable<Guid>>())).Verifiable();
            _memberRepositoryMock.Setup(repo => repo.BatchCreateAsync(It.IsAny<IEnumerable<Member>>())).ThrowsAsync(new Exception()).Verifiable();

            // Act
            var result = () => _sut.BatchCreateMembersAsync(memberToCreate);

            // Assert
            await result.Should().ThrowAsync<Exception>();

            _identityProviderServiceMock.Verify();
            _identityProviderServiceMock.VerifyNoOtherCalls();

            _memberRepositoryMock.Verify();
            _memberRepositoryMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        public async Task BatchDeleteAsync_MembersExist_DeleteUsers()
        {
            // Arrange
            var membersToDelete = GetMembersToDelete();
            var usersToDelete = membersToDelete.Select(member => member.User);

            _memberRepositoryMock.Setup(repo => repo.GetByCustomerNumbersAsync(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync(membersToDelete)
                .Verifiable();

            _userRepositoryMock.Setup(repo => repo.BatchDeleteAsync(It.IsAny<IEnumerable<User>>())).Verifiable();
            _identityProviderServiceMock.Setup(service => service.BatchDeleteUsersAsync(It.IsAny<IEnumerable<Guid>>())).Verifiable();

            // Act
            await _sut.BatchDeleteUsersAsync(membersToDelete.Select(member => member.CustomerNumber));

            // Assert
            _memberRepositoryMock.Verify();
            _memberRepositoryMock.VerifyNoOtherCalls();

            _userRepositoryMock.Verify();
            _userRepositoryMock.VerifyNoOtherCalls();

            _identityProviderServiceMock.Verify();
            _identityProviderServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        public async Task BatchDeleteAsync_MembersDoNotExist_DoNotDeleteUsers()
        {
            // Arrange
            _memberRepositoryMock.Setup(repo => repo.GetByCustomerNumbersAsync(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync([])
                .Verifiable();

            _userRepositoryMock.Setup(repo => repo.BatchDeleteAsync(It.IsAny<IEnumerable<User>>())).Verifiable();
            _identityProviderServiceMock.Setup(service => service.BatchDeleteUsersAsync(It.IsAny<IEnumerable<Guid>>())).Verifiable();

            // Act
            await _sut.BatchDeleteUsersAsync([74859]);

            // Assert
            _memberRepositoryMock.Verify();
            _memberRepositoryMock.VerifyNoOtherCalls();

            _userRepositoryMock.Verify(repo => repo.BatchDeleteAsync(It.IsAny<IEnumerable<User>>()), Times.Never);
            _identityProviderServiceMock.Verify(service => service.BatchDeleteUsersAsync(It.IsAny<IEnumerable<Guid>>()), Times.Never);
        }

        private static MemberDto[] GetMembersToCreate() =>
            [
                new()
                {
                    CustomerNumber = 123456,
                    FirstName = "Joe",
                    LastName = "Doe",
                    User = new()
                    {
                        Email = "test@test.com",
                        UserStatusTypeId = 1
                    }
                }
            ];

        private static List<Member> GetMembersToDelete() => [new(123456, "Joe", "Doe", null, null, null, new(Guid.NewGuid(), 123456, "test@test.com", null))];
    }
}
