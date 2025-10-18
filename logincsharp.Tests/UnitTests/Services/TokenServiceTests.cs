using FluentAssertions;
using Microsoft.Extensions.Configuration;
using logincsharp.Models;
using logincsharp.Services;
using System.IdentityModel.Tokens.Jwt;
using Xunit;

namespace logincsharp.Tests.UnitTests.Services;

public class TokenServiceTests
{
    private readonly TokenService _sut;
    private readonly IConfiguration _configuration;

    public TokenServiceTests()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            {"JwtSettings:SecretKey", "SuperSecretKeyForJWTTokenGeneration123456"},
            {"JwtSettings:Issuer", "test-issuer"},
            {"JwtSettings:Audience", "test-audience"}
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings!)
            .Build();

        _sut = new TokenService(_configuration);
    }

    [Fact]
    public void GenerateToken_ShouldReturnValidJwtToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };

        var token = _sut.GenerateToken(user);

        token.Should().NotBeNullOrEmpty();
        token.Split('.').Should().HaveCount(3);
    }

    [Fact]
    public void GenerateToken_ShouldContainUserIdAndEmailClaims()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };

        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        var subClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub");
        var emailClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "email");

        subClaim.Should().NotBeNull();
        subClaim!.Value.Should().Be(user.Id.ToString());
        
        emailClaim.Should().NotBeNull();
        emailClaim!.Value.Should().Be(user.Email);
    }

    [Fact]
    public void GenerateToken_ShouldContainIssuerAndAudience()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };

        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        jwtToken.Issuer.Should().Be("test-issuer");
        jwtToken.Audiences.Should().Contain("test-audience");
    }

    [Fact]
    public void GenerateToken_ShouldSetExpirationTime()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };

        var token = _sut.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        jwtToken.ValidTo.Should().BeAfter(DateTime.UtcNow);
        jwtToken.ValidTo.Should().BeCloseTo(DateTime.UtcNow.AddHours(2), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void GenerateToken_ForDifferentUsers_ShouldReturnDifferentTokens()
    {
        var user1 = new User
        {
            Id = Guid.NewGuid(),
            Name = "User 1",
            Email = "user1@example.com",
            Cpf = "11111111111",
            PasswordHash = "hashedPassword"
        };

        var user2 = new User
        {
            Id = Guid.NewGuid(),
            Name = "User 2",
            Email = "user2@example.com",
            Cpf = "22222222222",
            PasswordHash = "hashedPassword"
        };

        var token1 = _sut.GenerateToken(user1);
        var token2 = _sut.GenerateToken(user2);

        token1.Should().NotBe(token2);
    }
}
