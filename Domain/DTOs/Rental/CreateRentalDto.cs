using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Rental;

public class CreateRentalDto
{
    [Required]
    public required Guid UserId { get; set; }
    [Required]
    public required Guid CarId { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
}