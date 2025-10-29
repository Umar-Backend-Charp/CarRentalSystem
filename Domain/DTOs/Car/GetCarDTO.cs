namespace Domain.DTOs.Car;

public class GetCarDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public double DailyPrice { get; set; }
    public string? ImagePath { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}