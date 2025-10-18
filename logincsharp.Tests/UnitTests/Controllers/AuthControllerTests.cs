using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using logincsharp.Controllers;
using logincsharp.Data;
using logincsharp.Dtos.Auth;
using logincsharp.Models;
using logincsharp.Services;
using Xunit;

namespace logincsharp.Tests.UnitTests.Controllers;

public class AuthControllerTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<IPasswordService> _passwordServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly AuthController _sut;

    public AuthControllerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _passwordServiceMock = new Mock<IPasswordService>();
        _tokenServiceMock = new Mock<ITokenService>();

        _sut = new AuthController(_context, _passwordServiceMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Login_WithValidEmailAndPassword_ShouldReturnToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var loginDto = new LoginDto
        {
            Identifier = "test@example.com",
            Password = "senha123"
        };

        _passwordServiceMock.Setup(x => x.VerifyPassword(loginDto.Password, user.PasswordHash))
            .Returns(true);
        _tokenServiceMock.Setup(x => x.GenerateToken(user))
            .Returns("fake-jwt-token");

        var result = await _sut.Login(loginDto);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var token = okResult.Value.Should().BeAssignableTo<object>().Subject;
        token.GetType().GetProperty("token")!.GetValue(token).Should().Be("fake-jwt-token");
    }

    [Fact]
    public async Task Login_WithValidNameAndPassword_ShouldReturnToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var loginDto = new LoginDto
        {
            Identifier = "Test User",
            Password = "senha123"
        };

        _passwordServiceMock.Setup(x => x.VerifyPassword(loginDto.Password, user.PasswordHash))
            .Returns(true);
        _tokenServiceMock.Setup(x => x.GenerateToken(user))
            .Returns("fake-jwt-token");

        var result = await _sut.Login(loginDto);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Login_WithValidCpfAndPassword_ShouldReturnToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var loginDto = new LoginDto
        {
            Identifier = "12345678901",
            Password = "senha123"
        };

        _passwordServiceMock.Setup(x => x.VerifyPassword(loginDto.Password, user.PasswordHash))
            .Returns(true);
        _tokenServiceMock.Setup(x => x.GenerateToken(user))
            .Returns("fake-jwt-token");

        var result = await _sut.Login(loginDto);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Login_WithInvalidIdentifier_ShouldReturnUnauthorized()
    {
        var loginDto = new LoginDto
        {
            Identifier = "nonexistent@example.com",
            Password = "senha123"
        };

        var result = await _sut.Login(loginDto);

        var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        var value = unauthorizedResult.Value.Should().BeAssignableTo<object>().Subject;
        value.GetType().GetProperty("message")!.GetValue(value).Should().Be("Invalid credentials");
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hashedPassword"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var loginDto = new LoginDto
        {
            Identifier = "test@example.com",
            Password = "wrongPassword"
        };

        _passwordServiceMock.Setup(x => x.VerifyPassword(loginDto.Password, user.PasswordHash))
            .Returns(false);

        var result = await _sut.Login(loginDto);

        var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        var value = unauthorizedResult.Value.Should().BeAssignableTo<object>().Subject;
        value.GetType().GetProperty("message")!.GetValue(value).Should().Be("Invalid credentials");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
