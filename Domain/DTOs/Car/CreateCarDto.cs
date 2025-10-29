using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Domain.DTOs.Car;

public class CreateCarDto
{
    [Required]
    [StringLength(50), MinLength(3)]
    public required string Brand { get; set; }
    [Required]
    [StringLength(50), MinLength(3)]
    public required string Model { get; set; }
    [Required]
    [Range(1900, 9999, ErrorMessage = "Year must be between 1900 and 9999.")]
    public required int Year { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public double DailyPrice { get; set; }
    public IFormFile? Image { get; set; }
}