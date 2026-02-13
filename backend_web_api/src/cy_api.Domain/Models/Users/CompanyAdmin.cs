using cy_api.Domain.Models.Company;

namespace cy_api.Domain.Models.Users;

public class CompanyAdmin
{
    public Guid CompanyId { get; set; }
    public Company.Company? Company { get; set; }
    
    public Guid UserId { get; set; }
    public SystemUser? User { get; set; }
}