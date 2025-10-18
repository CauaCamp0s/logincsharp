using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using logincsharp.Dtos.Auth;
using logincsharp.Dtos.User;
using Xunit;

namespace logincsharp.Tests.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateUser_AndLogin_ShouldReturnToken()
    {
        var createUserDto = new CreateUserDto
        {
            Name = "Integration Test User",
            Email = $"integration{Guid.NewGuid()}@test.com",
            Cpf = GenerateRandomCpf(),
            Password = "senha123"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/users", createUserDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createResult = await createResponse.Content.ReadFromJsonAsync<UserWithTokenDto>();
        createResult.Should().NotBeNull();
        createResult!.Name.Should().Be(createUserDto.Name);
        createResult.Email.Should().Be(createUserDto.Email);
        createResult.Cpf.Should().Be(createUserDto.Cpf);
        createResult.Token.Should().NotBeNullOrEmpty();

        var loginDtoEmail = new LoginDto
        {
            Identifier = createUserDto.Email,
            Password = createUserDto.Password
        };

        var loginResponseEmail = await _client.PostAsJsonAsync("/api/auth/login", loginDtoEmail);

        loginResponseEmail.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginResultEmail = await loginResponseEmail.Content.ReadFromJsonAsync<JsonElement>();
        loginResultEmail.GetProperty("token").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithName_ShouldWork()
    {
        var createUserDto = new CreateUserDto
        {
            Name = "Test Name Login",
            Email = $"namelogin{Guid.NewGuid()}@test.com",
            Cpf = GenerateRandomCpf(),
            Password = "senha123"
        };

        await _client.PostAsJsonAsync("/api/users", createUserDto);

        var loginDto = new LoginDto
        {
            Identifier = "Test Name Login",
            Password = "senha123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("token").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithCpf_ShouldWork()
    {
        var cpf = GenerateRandomCpf();
        var createUserDto = new CreateUserDto
        {
            Name = "Test CPF Login",
            Email = $"cpflogin{Guid.NewGuid()}@test.com",
            Cpf = cpf,
            Password = "senha123"
        };

        await _client.PostAsJsonAsync("/api/users", createUserDto);

        var loginDto = new LoginDto
        {
            Identifier = cpf,
            Password = "senha123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUsers_WithoutToken_ShouldReturnUnauthorized()
    {
        var response = await _client.GetAsync("/api/users");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetUsers_WithValidToken_ShouldReturnUsers()
    {
        var createUserDto = new CreateUserDto
        {
            Name = "Test Auth User",
            Email = $"authtest{Guid.NewGuid()}@test.com",
            Cpf = GenerateRandomCpf(),
            Password = "senha123"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/users", createUserDto);
        var createResult = await createResponse.Content.ReadFromJsonAsync<UserWithTokenDto>();
        var token = createResult!.Token;

        _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        var response = await _client.GetAsync("/api/users");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var users = await response.Content.ReadFromJsonAsync<List<UserResponseDto>>();
        users.Should().NotBeNull();
        users!.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateEmail_ShouldReturnBadRequest()
    {
        var email = $"duplicate{Guid.NewGuid()}@test.com";
        var createUserDto1 = new CreateUserDto
        {
            Name = "User 1",
            Email = email,
            Cpf = GenerateRandomCpf(),
            Password = "senha123"
        };

        var createUserDto2 = new CreateUserDto
        {
            Name = "User 2",
            Email = email,
            Cpf = GenerateRandomCpf(),
            Password = "senha123"
        };

        await _client.PostAsJsonAsync("/api/users", createUserDto1);
        var response = await _client.PostAsJsonAsync("/api/users", createUserDto2);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateCpf_ShouldReturnBadRequest()
    {
        var cpf = GenerateRandomCpf();
        var createUserDto1 = new CreateUserDto
        {
            Name = "User 1",
            Email = $"user1{Guid.NewGuid()}@test.com",
            Cpf = cpf,
            Password = "senha123"
        };

        var createUserDto2 = new CreateUserDto
        {
            Name = "User 2",
            Email = $"user2{Guid.NewGuid()}@test.com",
            Cpf = cpf,
            Password = "senha123"
        };

        await _client.PostAsJsonAsync("/api/users", createUserDto1);
        var response = await _client.PostAsJsonAsync("/api/users", createUserDto2);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
    {
        var createUserDto = new CreateUserDto
        {
            Name = "Test User",
            Email = $"invalidpass{Guid.NewGuid()}@test.com",
            Cpf = GenerateRandomCpf(),
            Password = "correctPassword"
        };

        await _client.PostAsJsonAsync("/api/users", createUserDto);

        var loginDto = new LoginDto
        {
            Identifier = createUserDto.Email,
            Password = "wrongPassword"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompleteUserLifecycle_ShouldWork()
    {
        var createDto = new CreateUserDto
        {
            Name = "Lifecycle User",
            Email = $"lifecycle{Guid.NewGuid()}@test.com",
            Cpf = GenerateRandomCpf(),
            Password = "senha123"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/users", createDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createResult = await createResponse.Content.ReadFromJsonAsync<UserWithTokenDto>();
        var userId = createResult!.Id;
        var token = createResult.Token;

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        
        var getResponse = await client.GetAsync($"/api/users/{userId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updateDto = new UpdateUserDto
        {
            Name = "Updated Lifecycle User"
        };

        var updateResponse = await client.PutAsJsonAsync($"/api/users/{userId}", updateDto);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var verifyResponse = await client.GetAsync($"/api/users/{userId}");
        var verifyResult = await verifyResponse.Content.ReadFromJsonAsync<UserResponseDto>();
        verifyResult!.Name.Should().Be("Updated Lifecycle User");

        var deleteResponse = await client.DeleteAsync($"/api/users/{userId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var deletedResponse = await client.GetAsync($"/api/users/{userId}");
        deletedResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static string GenerateRandomCpf()
    {
        var random = new Random();
        return random.Next(10000000, 99999999).ToString() + random.Next(100, 999).ToString();
    }
}
