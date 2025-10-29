using Domain.Enums;

namespace Domain.Entities;

public class Rental : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CarId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime EndDate { get; set; }
    public double TotalPrice { get; set; } = 0;
    public Status Status { get; set; } = Status.Active;
    
    public User? TheUser { get; set; }
    public Car? TheCar { get; set; }
}