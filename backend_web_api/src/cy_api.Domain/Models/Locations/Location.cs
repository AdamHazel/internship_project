using cy_api.Domain.Models.Company;
using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Models.Locations;

/*
 * Represents a physical arcade location
 * Belongs to a Company and can have multiple admins and operators
 */
public class Location
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string City { get; set; }
    public required string PostalCode { get; set; }
    public required string Country { get; set; }
    public bool IsActive { get; set; } = true;
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign key to Company
    public required Guid CompanyId { get; set; }
    
    // Navigation properties
    public Company.Company? Company { get; set; }
    public ICollection<LocationAdmin>? LocationAdmins { get; set; }
    public ICollection<LocationOperator>? LocationOperators { get; set; }
    
    // public Payment PaymentInformation { get; set; } // Noe å tenke på å legge inn?
}