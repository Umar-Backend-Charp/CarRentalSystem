using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Car : BaseEntity
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public double DailyPrice { get; set; }
    public string? ImagePath { get; set; }
    public bool IsAvailable { get; set; } = true;
}