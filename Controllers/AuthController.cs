using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using logincsharp.Data;
using logincsharp.Dtos.Auth;
using logincsharp.Services;

namespace logincsharp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public AuthController(AppDbContext context, IPasswordService passwordService, ITokenService tokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => 
            u.Email == loginDto.Identifier || 
            u.Name == loginDto.Identifier || 
            u.Cpf == loginDto.Identifier);

        if (user == null)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        if (!_passwordService.VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        var token = _tokenService.GenerateToken(user);

        return Ok(new { token });
    }
}
