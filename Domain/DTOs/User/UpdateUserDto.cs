using System.ComponentModel.DataAnnotations;
using Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Domain.DTOs.User;

public class UpdateUserDto
{
    [Required]
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public Role? Role { get; set; }
    public IFormFile? ProfileImage { get; set; }
}