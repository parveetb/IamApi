using AwesomeAssertions;
using IAM.Api.Models.SeedingData;
using System.ComponentModel.DataAnnotations;

namespace IAM.UnitTests.Controllers.Models.SeedingData
{
    [TestClass]
    public class AddMemberSeedDataViewModelTests
    {
        private readonly List<ValidationResult> _validationResults = [];

        [TestMethod]
        public void MissingRequiredFields_ShouldFailValidation()
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel();

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.CustomerNumber))).Should().BeTrue();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.FirstName))).Should().BeTrue();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.LastName))).Should().BeTrue();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.User))).Should().BeTrue();
        }

        [TestMethod]
        public void AllRequiredFieldsProvided_ShouldPassValidation()
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel
            {
                CustomerNumber = 123,
                FirstName = "John",
                LastName = "Doe",
                User = new AddUserSeedDataViewModel { Email = "test@test.com", UserStatusTypeId = 1 }
            };

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeTrue();
            _validationResults.Should().BeEmpty();
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(0)]
        public void CustomerNumber_InvalidValue_ShouldFailValidation(int invalidCustomerNumber)
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel
            {
                CustomerNumber = invalidCustomerNumber,
                FirstName = "Joe",
                LastName = "Doe",
                User = new AddUserSeedDataViewModel { Email = "test@test.com", UserStatusTypeId = 1 }
            };

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.CustomerNumber))).Should().BeTrue();
        }

        [TestMethod]
        public void FirstName_ExceedsMaxLength_ShouldFailValidation()
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel
            {
                CustomerNumber = 123,
                FirstName = new string('A', 31), // Exceeds MaxLength(30)
                LastName = "Doe",
                User = new AddUserSeedDataViewModel { Email = "test@test.com", UserStatusTypeId = 1 }
            };

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.FirstName))).Should().BeTrue();
        }

        [TestMethod]
        public void LastName_ExceedsMaxLength_ShouldFailValidation()
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel
            {
                CustomerNumber = 123,
                FirstName = "Joe",
                LastName = new string('A', 46),
                User = new AddUserSeedDataViewModel { Email = "test@test.com", UserStatusTypeId = 1 }
            };

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.LastName))).Should().BeTrue();
        }

        [TestMethod]
        public void NINumber_ExceedsMaxLength_ShouldFailValidation()
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel
            {
                CustomerNumber = 123,
                FirstName = "Joe",
                LastName = "Doe",
                NINumber = new string('A', 10),
                User = new AddUserSeedDataViewModel { Email = "test@test.com", UserStatusTypeId = 1 }
            };

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.NINumber))).Should().BeTrue();
        }

        [TestMethod]
        public void PostCode_ExceedsMaxLength_ShouldFailValidation()
        {
            // Arrange
            var member = new AddMemberSeedDataViewModel
            {
                CustomerNumber = 123,
                FirstName = "Joe",
                LastName = "Doe",
                Postcode = new string('A', 26),
                User = new AddUserSeedDataViewModel { Email = "test@test.com", UserStatusTypeId = 1 }
            };

            // Act
            var isValid = Validator.TryValidateObject(member, new(member), _validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            _validationResults.Exists(result => result.MemberNames.Contains(nameof(AddMemberSeedDataViewModel.Postcode))).Should().BeTrue();
        }
    }
}
