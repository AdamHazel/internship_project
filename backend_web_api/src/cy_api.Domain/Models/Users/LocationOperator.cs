using cy_api.Domain.Models.Company;
using cy_api.Domain.Models.Locations;

namespace cy_api.Domain.Models.Users;

/* LocationOperator - manages day-to-day operations at location  └[∵┌]
 * 
 * LocationId: required
 * CompanyId: derived from location's company
 * FullName stored in Auth0 as username
 */
public class LocationOperator : SystemUser
{
    public required Guid LocationId { get; set; }
    public Guid? CompanyId { get; set; }
    
    public Location? Location { get; set; }
    public Company.Company? Company { get; set; }
}
