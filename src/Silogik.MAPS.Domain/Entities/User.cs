namespace Silogik.MAPS.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int RoleId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Role? Role { get; set; }
}