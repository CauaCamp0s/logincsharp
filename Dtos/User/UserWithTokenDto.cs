namespace logincsharp.Dtos.User;

public class UserWithTokenDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Cpf { get; set; }
    public required string Token { get; set; }
}
