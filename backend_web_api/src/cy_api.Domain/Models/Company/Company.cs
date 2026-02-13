using System.Net.Mail;
using cy_api.Domain.Models.Locations;
using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Models.Company;

public class Company
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string ContactEmail { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    
    public ICollection<CompanyGame> CompanyGames { get; set; } = new HashSet<CompanyGame>();
    public ICollection<CompanyAdmin> CompanyAdmins { get; set; } = new HashSet<CompanyAdmin>();
    public ICollection<Location> Locations { get; set; } = new HashSet<Location>();
}