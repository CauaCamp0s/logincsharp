using FluentAssertions;
using logincsharp.Services;
using Xunit;

namespace logincsharp.Tests.UnitTests.Services;

public class PasswordServiceTests
{
    private readonly PasswordService _sut;

    public PasswordServiceTests()
    {
        _sut = new PasswordService();
    }

    [Fact]
    public void HashPassword_ShouldReturnHashedPassword()
    {
        var password = "senha123";

        var hashedPassword = _sut.HashPassword(password);

        hashedPassword.Should().NotBeNullOrEmpty();
        hashedPassword.Should().NotBe(password);
        hashedPassword.Should().StartWith("$2");
    }

    [Fact]
    public void HashPassword_ShouldReturnDifferentHashesForSamePassword()
    {
        var password = "senha123";

        var hash1 = _sut.HashPassword(password);
        var hash2 = _sut.HashPassword(password);

        hash1.Should().NotBe(hash2);
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
    {
        var password = "senha123";
        var hashedPassword = _sut.HashPassword(password);

        var result = _sut.VerifyPassword(password, hashedPassword);

        result.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
    {
        var correctPassword = "senha123";
        var incorrectPassword = "senha456";
        var hashedPassword = _sut.HashPassword(correctPassword);

        var result = _sut.VerifyPassword(incorrectPassword, hashedPassword);

        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a")]
    [InlineData("SenhaComCaracteresEspeciais!@#$%")]
    public void HashPassword_WithVariousInputs_ShouldSucceed(string password)
    {
        var hashedPassword = _sut.HashPassword(password);

        hashedPassword.Should().NotBeNullOrEmpty();
        _sut.VerifyPassword(password, hashedPassword).Should().BeTrue();
    }
}
