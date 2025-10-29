using Domain.Enums;

namespace Domain.DTOs.User;

public class GetUserDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public Role Role { get; set; }
    public bool IsVerified { get; set; }
    public string? ProfileImagePath { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}