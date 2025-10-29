namespace Domain.Filters;

public class CarFilter : BaseFilter
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public bool IsAvailable { get; set; } = true;
    public double? MinDailyPrice { get; set; }
    public double? MaxDailyPrice { get; set; }
}