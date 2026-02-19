using AwesomeAssertions;
using IAM.Domain.Attributes;
using IAM.Domain.Extensions;

namespace IAM.UnitTests.Domain
{
    [TestClass]
    public class EnumExtensionsTests
    {
        [TestMethod]
        [DataRow(DragonType.Fire, "Breathes fire and scorches enemies.")]
        [DataRow(DragonType.Ice, nameof(DragonType.Ice))]
        [DataRow(DragonType.Arcane, nameof(DragonType.Arcane))]
        public void GetDescription_ReturnsCorrectDescription(DragonType type, string expectedDescription)
        {
            // Act
            var description = type.GetDescription();

            // Assert
            description.Should().Be(expectedDescription);
        }

        [TestMethod]
        public void GetDescription_InvalidIndex_ReturnsError()
        {
            // Arrange
            const int invalidIndex = 99;
            var invalidEnumIndex = (DragonType)invalidIndex;

            // Act
            var result = invalidEnumIndex.GetDescription();

            // Assert
            result.Should().Be($"Error: Value {invalidIndex} is undefined.");
        }

        [TestMethod]
        [DataRow(DragonType.Fire, false)]
        [DataRow(DragonType.Shadow, true)]
        public void HasIgnoreForSelectListAttribute_ReturnsFalse_WhenNotDecorated(DragonType type, bool expected)
        {
            // Act
            var result = type.HasIgnoreForSelectListAttribute();

            // Assert
            result.Should().Be(expected);
        }

        [TestMethod]
        public void HasIgnoreForSelectListAttribute_InvalidIndex_ReturnsFalse()
        {
            // Arrange
            const int invalidIndex = 99;
            var invalidEnumIndex = (DragonType)invalidIndex;

            // Act
            var result = invalidEnumIndex.HasIgnoreForSelectListAttribute();

            // Assert
            result.Should().BeFalse();
        }

        public enum DragonType
        {
            Unknown = 0,
            [System.ComponentModel.Description("Breathes fire and scorches enemies.")]
            Fire = 1,
            Ice = 2,
            Storm = 3,
            Earth = 4,
            [IgnoreForSelectList]
            Shadow = 5,
            Light = 6,
            Poison = 7,
            Arcane = 8,
        }
    }
}
