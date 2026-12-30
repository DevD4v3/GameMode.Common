namespace GameMode.Common.Tests.Extensions;

public class EnumExtensionsTests
{
    [Test]
    public void GetDescription_WhenEnumValueHasDescription_ShouldReturnDescription()
    {
        // Act
        string description = TestEnum.First.GetDescription();

        // Assert
        description.Should().Be("First Value");
    }

    [Test]
    public void GetDescription_WhenEnumValueHasNoDescription_ShouldThrowInvalidOperationException()
    {
        // Act
        Action action = () => TestEnum.Second.GetDescription();

        // Assert
        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage(
                $"Enum value '{TestEnum.Second}' is missing a {nameof(DescriptionAttribute)}.");
    }

    [Test]
    public void GetDescription_WhenEnumValueIsUndefined_ShouldThrowInvalidOperationException()
    {
        // Arrange
        TestEnum value = (TestEnum)999;

        // Act
        Action action = () => value.GetDescription();

        // Assert
        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage(
                $"Enum value '{value}' does not correspond to a defined enum member.");
    }

    [Test]
    public void GetDisplayName_WhenEnumValueHasDisplayName_ShouldReturnDisplayName()
    {
        // Act
        string displayName = TestEnum.First.GetDisplayName();

        // Assert
        displayName.Should().Be("First Value");
    }

    [Test]
    public void GetDisplayName_WhenEnumValueHasNoDisplayName_ShouldThrowInvalidOperationException()
    {
        // Act
        Action action = () => TestEnum.Second.GetDisplayName();

        // Assert
        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage(
                $"Enum value '{TestEnum.Second}' is missing a {nameof(DisplayNameAttribute)}.");
    }

    [Test]
    public void GetDisplayName_WhenEnumValueIsUndefined_ShouldThrowInvalidOperationException()
    {
        // Arrange
        TestEnum value = (TestEnum)999;

        // Act
        Action action = () => value.GetDisplayName();

        // Assert
        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage(
                $"Enum value '{value}' does not correspond to a defined enum member.");
    }
}
