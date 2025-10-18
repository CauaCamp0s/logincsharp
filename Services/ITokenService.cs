using logincsharp.Models;

namespace logincsharp.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}
