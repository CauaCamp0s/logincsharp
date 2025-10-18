namespace logincsharp.Dtos.User;

public class UserResponseDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Cpf { get; set; }
}
