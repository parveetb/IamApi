using AwesomeAssertions;
using IAM.Api.Controllers.v1._0;
using IAM.Api.Models.SeedingData;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Common.ResultPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Results;
using Moq;

namespace IAM.UnitTests.Controllers.v1._0
{
    [TestClass]
    public class SeedDataControllerTests
    {
        private readonly Mock<ISeedDataService> _seedingDataServiceMock = new();
        private readonly SeedDataController _sut;

        public SeedDataControllerTests() => _sut = new(_seedingDataServiceMock.Object);

        [TestMethod]
        public async Task Post_MemberDoesNotExist_ReturnsCreatedResponse()
        {
            // Arrange
            var memberToCreate = AddMemberRequests();
            List<(int customerNumber, Guid idpObjectId)> memberCreatedId = [(7418, Guid.NewGuid())];

            _seedingDataServiceMock.Setup(service => service.BatchCreateMembersAsync(It.IsAny<IEnumerable<MemberDto>>()))
                .ReturnsAsync(memberCreatedId)
                .Verifiable();

            // Act
            var result = await _sut.Post(AddMemberRequests());

            // Assert
            result.Should().BeOfType<CreatedResult>();

            _seedingDataServiceMock.Verify();
            _seedingDataServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]

        public async Task Post_MemberCreationFails_ReturnsFailureResponse()
        {
            // Arrange
            var memberToCreate = AddMemberRequests();

            _seedingDataServiceMock.Setup(service => service.BatchCreateMembersAsync(It.IsAny<IEnumerable<MemberDto>>()))
                .ReturnsAsync(new Error(Guid.NewGuid().ToString(), Guid.NewGuid().ToString()));

            // Act
            var result = await _sut.Post(AddMemberRequests());

            // Assert
            result.Should().BeOfType<ODataErrorResult>();

            _seedingDataServiceMock.Verify();
        }

        [TestMethod]
        public async Task BatchDelete_ReturnsNoContentResponse()
        {
            // Arrange
            int[] customerIdsToDelete = [1234, 4567];

            _seedingDataServiceMock.Setup(service => service.BatchDeleteUsersAsync(It.IsAny<IEnumerable<int>>())).Verifiable();

            // Act
            var result = await _sut.BatchDelete(customerIdsToDelete);

            // Assert
            result.Should().BeOfType<NoContentResult>();

            _seedingDataServiceMock.Verify();
            _seedingDataServiceMock.VerifyNoOtherCalls();
        }

        private static AddMemberSeedDataViewModel[] AddMemberRequests() =>
            [
                new()
                {
                    CustomerNumber = 123456,
                    FirstName = "Joe",
                    LastName = "Doe",
                    User = new()
                    {
                        Email = "joedoe@test.com",
                        UserStatusTypeId = 1
                    }
                },
                new()
                {
                    CustomerNumber = 456789,
                    FirstName = "Alex",
                    LastName = "Foo",
                    User = new()
                    {
                        Email = "alexfoo@test.com",
                        UserStatusTypeId = 1
                    }
                }
            ];
    }
}
