using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Domain.DTOs.Car;

public class UpdateCarDto
{
    [Required]
    public Guid Id { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public double? DailyPrice { get; set; }
    public IFormFile? Image { get; set; }
    public bool? IsAvailable { get; set; }
}