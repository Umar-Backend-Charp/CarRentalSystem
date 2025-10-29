using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.DTOs.Rental;

public class UpdateRentalDto
{
    [Required]
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public Guid? CarId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Status? Status { get; set; }
}