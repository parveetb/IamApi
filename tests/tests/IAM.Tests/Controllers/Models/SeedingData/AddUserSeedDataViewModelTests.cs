using AwesomeAssertions;
using IAM.Api.Models.SeedingData;
using System.ComponentModel.DataAnnotations;

namespace IAM.UnitTests.Controllers.Models.SeedingData
{
    [TestClass]
    public class AddUserSeedDataViewModelTests
    {
        private readonly List<ValidationResult> _validationResults = [];

        [TestMethod]
        public void MissingRequiredFields_ShouldFailValidation()
        {
            // Arrange
            var user = new AddUserSeedDataViewModel();

            // Act
            var isValid = Validator.TryValidateObject(user, new(user), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddUserSeedDataViewModel.Email))).Should().BeTrue();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddUserSeedDataViewModel.UserStatusTypeId))).Should().BeTrue();
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(4)]
        public void UserStatusTypeId_InvalidValue_ShouldFailValidation(int invalidUserStatusTypeId)
        {
            // Arrange
            var user = new AddUserSeedDataViewModel
            {
                Email = "user@example.com",
                AuthenticationPhoneNumber = "+441234567890",
                UserStatusTypeId = invalidUserStatusTypeId
            };

            // Act
            var isValid = Validator.TryValidateObject(user, new(user), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddUserSeedDataViewModel.UserStatusTypeId))).Should().BeTrue();
        }

        [TestMethod]
        public void ValidModel_ShouldPassValidation()
        {
            // Arrange
            var user = new AddUserSeedDataViewModel
            {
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
