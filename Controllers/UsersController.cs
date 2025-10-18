using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using logincsharp.Data;
using logincsharp.Dtos.User;
using logincsharp.Models;
using logincsharp.Services;

namespace logincsharp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public UsersController(AppDbContext context, IPasswordService passwordService, ITokenService tokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
    {
        var users = await _context.Users
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Cpf = u.Cpf
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<UserResponseDto>> GetUserById(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var userResponse = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Cpf = user.Cpf
        };

        return Ok(userResponse);
    }

    [HttpPost]
    public async Task<ActionResult<UserWithTokenDto>> CreateUser([FromBody] CreateUserDto createUserDto)
    {
        var existingEmail = await _context.Users.FirstOrDefaultAsync(u => u.Email == createUserDto.Email);
        if (existingEmail != null)
        {
            return BadRequest(new { message = "Email already in use" });
        }

        var existingCpf = await _context.Users.FirstOrDefaultAsync(u => u.Cpf == createUserDto.Cpf);
        if (existingCpf != null)
        {
            return BadRequest(new { message = "CPF already in use" });
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            Cpf = createUserDto.Cpf,
            PasswordHash = _passwordService.HashPassword(createUserDto.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _tokenService.GenerateToken(user);

        var userResponse = new UserWithTokenDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Cpf = user.Cpf,
            Token = token
        };

        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, userResponse);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto updateUserDto)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        if (!string.IsNullOrWhiteSpace(updateUserDto.Name))
        {
            user.Name = updateUserDto.Name;
        }

        if (!string.IsNullOrWhiteSpace(updateUserDto.Email))
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email == updateUserDto.Email && u.Id != id);
            if (emailExists)
            {
                return BadRequest(new { message = "Email already in use" });
            }
            user.Email = updateUserDto.Email;
        }

        if (!string.IsNullOrWhiteSpace(updateUserDto.Cpf))
        {
            var cpfExists = await _context.Users.AnyAsync(u => u.Cpf == updateUserDto.Cpf && u.Id != id);
            if (cpfExists)
            {
                return BadRequest(new { message = "CPF already in use" });
            }
            user.Cpf = updateUserDto.Cpf;
        }

        if (!string.IsNullOrWhiteSpace(updateUserDto.Password))
        {
            user.PasswordHash = _passwordService.HashPassword(updateUserDto.Password);
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
