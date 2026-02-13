namespace cy_api.Domain.Models.Company;

public class CompanyPricePlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool IsAccepted {get; set;}
    public int PriceOre { get; set; }
    public DateTimeOffset? StartDateAndTime { get; set; }
    public DateTimeOffset? EndDateAndTime { get; set; }
}