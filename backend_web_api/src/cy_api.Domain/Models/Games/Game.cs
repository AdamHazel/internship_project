using cy_api.Domain.Enums;
using cy_api.Domain.Models.Company;
using cy_api.Domain.Models.Price_Plans;

namespace cy_api.Domain.Models.Games;

public class Game
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string ManifestKey { get; set; }
    
    public Guid? BasicPricePlanId { get; set; }
    public BasicPricePlan? BasicPricePlan { get; set; }
    
    public ICollection<CompanyGame> CompanyGames { get; set; } = new HashSet<CompanyGame>();
}