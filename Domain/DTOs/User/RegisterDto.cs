using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Domain.DTOs.User;

public class RegisterDto
{
    [Required]
    [StringLength(50), MinLength(3)]
    public required string FullName { get; set; }
    [EmailAddress]
    public required string Email { get; set; }
    [Required]
    [MinLength(8)]
    public required string Password { get; set; }
    public IFormFile? ProfileImage { get; set; }
}