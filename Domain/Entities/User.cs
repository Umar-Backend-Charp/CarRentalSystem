using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public Role Role { get; set; } = Role.User;
    public bool IsVerified { get; set; } = false;
    public string VerificationCode { get; set; } = string.Empty;
    public string? ProfileImagePath { get; set; }
    
    public List<Rental> MyRentals { get; set; } = new List<Rental>();
}