using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using logincsharp.Controllers;
using logincsharp.Data;
using logincsharp.Dtos.User;
using logincsharp.Models;
using logincsharp.Services;
using Xunit;

namespace logincsharp.Tests.UnitTests.Controllers;

public class UsersControllerTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<IPasswordService> _passwordServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly UsersController _sut;

    public UsersControllerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _passwordServiceMock = new Mock<IPasswordService>();
        _tokenServiceMock = new Mock<ITokenService>();

        _sut = new UsersController(_context, _passwordServiceMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task GetAllUsers_ShouldReturnAllUsers()
    {
        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                Name = "User 1",
                Email = "user1@example.com",
                Cpf = "11111111111",
                PasswordHash = "hash1"
            },
            new User
            {
                Id = Guid.NewGuid(),
                Name = "User 2",
                Email = "user2@example.com",
                Cpf = "22222222222",
                PasswordHash = "hash2"
            }
        };

        await _context.Users.AddRangeAsync(users);
        await _context.SaveChangesAsync();

        var result = await _sut.GetAllUsers();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUsers = okResult.Value.Should().BeAssignableTo<IEnumerable<UserResponseDto>>().Subject;
        returnedUsers.Should().HaveCount(2);
        returnedUsers.Should().NotContain(u => u.GetType().GetProperty("PasswordHash") != null);
    }

    [Fact]
    public async Task GetUserById_WithValidId_ShouldReturnUser()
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

        var result = await _sut.GetUserById(user.Id);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUser = okResult.Value.Should().BeAssignableTo<UserResponseDto>().Subject;
        returnedUser.Id.Should().Be(user.Id);
        returnedUser.Name.Should().Be(user.Name);
        returnedUser.Email.Should().Be(user.Email);
        returnedUser.Cpf.Should().Be(user.Cpf);
    }

    [Fact]
    public async Task GetUserById_WithInvalidId_ShouldReturnNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        var result = await _sut.GetUserById(nonExistentId);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CreateUser_WithValidData_ShouldReturnCreatedUserWithToken()
    {
        var createDto = new CreateUserDto
        {
            Name = "New User",
            Email = "newuser@example.com",
            Cpf = "98765432100",
            Password = "senha123"
        };

        _passwordServiceMock.Setup(x => x.HashPassword(createDto.Password))
            .Returns("hashedPassword");
        _tokenServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>()))
            .Returns("fake-jwt-token");

        var result = await _sut.CreateUser(createDto);

        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var returnedUser = createdResult.Value.Should().BeAssignableTo<UserWithTokenDto>().Subject;
        returnedUser.Name.Should().Be(createDto.Name);
        returnedUser.Email.Should().Be(createDto.Email);
        returnedUser.Cpf.Should().Be(createDto.Cpf);
        returnedUser.Token.Should().Be("fake-jwt-token");
    }

    [Fact]
    public async Task CreateUser_WithDuplicateEmail_ShouldReturnBadRequest()
    {
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Name = "Existing User",
            Email = "existing@example.com",
            Cpf = "11111111111",
            PasswordHash = "hash"
        };
        await _context.Users.AddAsync(existingUser);
        await _context.SaveChangesAsync();

        var createDto = new CreateUserDto
        {
            Name = "New User",
            Email = "existing@example.com",
            Cpf = "22222222222",
            Password = "senha123"
        };

        var result = await _sut.CreateUser(createDto);

        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var value = badRequestResult.Value.Should().BeAssignableTo<object>().Subject;
        value.GetType().GetProperty("message")!.GetValue(value).Should().Be("Email already in use");
    }

    [Fact]
    public async Task CreateUser_WithDuplicateCpf_ShouldReturnBadRequest()
    {
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Name = "Existing User",
            Email = "existing@example.com",
            Cpf = "11111111111",
            PasswordHash = "hash"
        };
        await _context.Users.AddAsync(existingUser);
        await _context.SaveChangesAsync();

        var createDto = new CreateUserDto
        {
            Name = "New User",
            Email = "newuser@example.com",
            Cpf = "11111111111",
            Password = "senha123"
        };

        var result = await _sut.CreateUser(createDto);

        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var value = badRequestResult.Value.Should().BeAssignableTo<object>().Subject;
        value.GetType().GetProperty("message")!.GetValue(value).Should().Be("CPF already in use");
    }

    [Fact]
    public async Task UpdateUser_WithValidData_ShouldReturnNoContent()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Original Name",
            Email = "original@example.com",
            Cpf = "12345678901",
            PasswordHash = "hash"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var updateDto = new UpdateUserDto
        {
            Name = "Updated Name",
            Email = "updated@example.com",
            Cpf = "98765432100"
        };

        var result = await _sut.UpdateUser(user.Id, updateDto);

        result.Should().BeOfType<NoContentResult>();
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser!.Name.Should().Be(updateDto.Name);
        updatedUser.Email.Should().Be(updateDto.Email);
        updatedUser.Cpf.Should().Be(updateDto.Cpf);
    }

    [Fact]
    public async Task UpdateUser_WithInvalidId_ShouldReturnNotFound()
    {
        var nonExistentId = Guid.NewGuid();
        var updateDto = new UpdateUserDto { Name = "Updated Name" };

        var result = await _sut.UpdateUser(nonExistentId, updateDto);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task UpdateUser_WithDuplicateEmail_ShouldReturnBadRequest()
    {
        var user1 = new User
        {
            Id = Guid.NewGuid(),
            Name = "User 1",
            Email = "user1@example.com",
            Cpf = "11111111111",
            PasswordHash = "hash"
        };
        var user2 = new User
        {
            Id = Guid.NewGuid(),
            Name = "User 2",
            Email = "user2@example.com",
            Cpf = "22222222222",
            PasswordHash = "hash"
        };
        await _context.Users.AddRangeAsync(user1, user2);
        await _context.SaveChangesAsync();

        var updateDto = new UpdateUserDto
        {
            Email = "user2@example.com"
        };

        var result = await _sut.UpdateUser(user1.Id, updateDto);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task DeleteUser_WithValidId_ShouldReturnNoContent()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test@example.com",
            Cpf = "12345678901",
            PasswordHash = "hash"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var result = await _sut.DeleteUser(user.Id);

        result.Should().BeOfType<NoContentResult>();
        var deletedUser = await _context.Users.FindAsync(user.Id);
        deletedUser.Should().BeNull();
    }

    [Fact]
    public async Task DeleteUser_WithInvalidId_ShouldReturnNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        var result = await _sut.DeleteUser(nonExistentId);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
