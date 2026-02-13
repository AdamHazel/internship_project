using cy_api.Domain.Models.Company;
using cy_api.Domain.Models.Locations;

namespace cy_api.Domain.Models.Users;

/* LocationAdmin -> manages operators at assigned location(s)  <('-'<)
 * 
 * LocationId: optional (can be assigned later)
 * CompanyId: required
 * FullName stored in Auth0 as username
 */
public class LocationAdmin : SystemUser
{
    public Guid? LocationId { get; set; }
    public required Guid CompanyId { get; set; }
    
    // Navigation properties
    public Location? Location { get; set; }
    public Company.Company? Company { get; set; }
}