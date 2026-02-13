using cy_api.Domain.Models.Games;

namespace cy_api.Domain.Models.Company;

public class CompanyGame
{
    public Guid CompanyId { get; set; }
    public Company? Company {get; set;}
    
    public Guid GameId { get; set; }
    public Game? Game {get; set;}
    
    public DateTimeOffset? CreatedAt { get; set; }
}