using AwesomeAssertions;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Services;
using IAM.Domain.Entities;
using Moq;

namespace IAM.UnitTests.Services
{
    [TestClass]
    public class UniqueIdentifierServiceTests
    {
        private readonly Mock<IUniqueIdentifierRepository> _mockUniqueIdentifierRepository = new();
        private readonly Mock<IMemberRepository> _mockMemberRepository = new();
        private readonly Mock<IApplicationRepository> _mockApplicationRepository = new();
        private readonly UniqueIdentifierService _sut;

        public UniqueIdentifierServiceTests()
        {
            _sut = new UniqueIdentifierService(_mockUniqueIdentifierRepository.Object, _mockMemberRepository.Object,
                _mockApplicationRepository.Object);
        }

        [TestMethod]
        public async Task UpsertAsync_ApplicationNotFound_ThrowsApplicationNotFoundError()
        {
            IAM.Domain.Entities.Application application = null!;

            _mockApplicationRepository.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(application);

            Func<Task> act = async () => await Task.Run(() => _sut.UpsertAsync(123456, "App", Guid.NewGuid()));

            await act.Should().ThrowAsync<ApplicationNotFoundException>();
        }

        [TestMethod]
        public async Task UpsertAsync_MemberNotFound_ThrowsMemberNotFoundError()
        {
            Member member = null!;

            _mockApplicationRepository.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(member);

            Func<Task> act = async () => await Task.Run(() => _sut.UpsertAsync(123456, "App", Guid.NewGuid()));

            await act.Should().ThrowAsync<MemberNotFoundException>();
        }

        [TestMethod]
        public async Task UpsertAsync_DeletesPrevEntity_ReturnsTrue()
        {
            UserUniqueIdentifier userUniqueIdentifier = null!;

            _mockApplicationRepository.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUniqueIdentifierRepository.Setup(s => s.GetByApplicationNameAsync(It.IsAny<long>(), It.IsAny<string>())).ReturnsAsync(userUniqueIdentifier);

            var result = await _sut.UpsertAsync(123456, "App", Guid.NewGuid());

            result.Should().BeFalse();
        }

        [TestMethod]
        public async Task UpsertAsync_DoesNotDeletePrevEntity_ReturnsFalse()
        {
            _mockApplicationRepository.Setup(s => s.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(Application);
            _mockMemberRepository.Setup(s => s.GetByCustomerNumberAsync(It.IsAny<long>())).ReturnsAsync(Member);
            _mockUniqueIdentifierRepository.Setup(s => s.GetByApplicationNameAsync(It.IsAny<long>(), It.IsAny<string>())).ReturnsAsync(UserUniqueIdentifier);

            var result = await _sut.UpsertAsync(123456, "App", Guid.NewGuid());

            result.Should().BeTrue();
        }

        private static Member Member => new(123456, "John", "Smith", null, null, null, new(98765, Guid.NewGuid(), 123456, "test@test.com", null, 1));

        private static IAM.Domain.Entities.Application Application => new(748596, "App", "12345678", null);

        private static UserUniqueIdentifier UserUniqueIdentifier => new(Guid.NewGuid(), 1, 1);
    }
}
