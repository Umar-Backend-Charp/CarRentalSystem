using Domain.Enums;

namespace Domain.Filters;

public class RentalFilter : BaseFilter
{
    public Status Status { get; set; } = Status.Completed;
}