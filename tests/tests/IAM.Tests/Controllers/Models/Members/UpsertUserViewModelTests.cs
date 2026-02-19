using AwesomeAssertions;
using IAM.Application.Models.Members;
using System.ComponentModel.DataAnnotations;

namespace IAM.UnitTests.Controllers.Models.Members
{
    [TestClass]
    public class UpsertUserViewModelTests
    {
        private readonly List<ValidationResult> _validationResults = [];

        [TestMethod]
        public void MissingRequiredFields_ShouldFailValidation()
        {
            // Arrange
            var user = new UpsertUserViewModel();

            // Act
            var isValid = Validator.TryValidateObject(user, new(user), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(UpsertUserViewModel.IdpObjectId))).Should().BeTrue();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(UpsertUserViewModel.Email))).Should().BeTrue();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(UpsertUserViewModel.UserStatusTypeId))).Should().BeTrue();
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(4)]
        public void UserStatusTypeId_InvalidValue_ShouldFailValidation(int invalidUserStatusTypeId)
        {
            // Arrange
            var user = new UpsertUserViewModel
            {
                IdpObjectId = Guid.NewGuid(),
                Email = "user@example.com",
                AuthenticationPhoneNumber = "+441234567890",
                UserStatusTypeId = invalidUserStatusTypeId
            };

            // Act
            var isValid = Validator.TryValidateObject(user, new(user), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(UpsertUserViewModel.UserStatusTypeId))).Should().BeTrue();
        }

        [TestMethod]
        public void ValidModel_ShouldPassValidation()
        {
            // Arrange
            var user = new UpsertUserViewModel
            {
                IdpObjectId = Guid.NewGuid(),
                Email = "user@example.com",
                AuthenticationPhoneNumber = "+441234567890",
                UserStatusTypeId = 1
            };

            // Act
            var isValid = Validator.TryValidateObject(user, new(user), _validationResults, true);

            // Assert
            isValid.Should().BeTrue();
            _validationResults.Should().BeEmpty();
        }
    }
}
