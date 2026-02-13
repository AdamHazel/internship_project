using cy_api.Domain.Models.Games;

namespace cy_api.Domain.Models.Price_Plans;

public class BasicPricePlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int PriceOre { get; set; }
    public string PricePlanName { get; set; } = null!;
    public string PricePlanDescription { get; set; } = null!;
    public bool Editable { get; set; }
    
    public ICollection<Game> Games { get; set; } = new HashSet<Game>();
}