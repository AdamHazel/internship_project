namespace cy_api.Domain.Models.Users;

/* 
 * Abstract base class for all user types in the system └[･⌣･]┘
 * 
 * SHARED PROPERTIES:
 * - Id: Database primary key (Guid)
 * - ExternalId: Auth0 user_id (i stilen "auth0|abc123")
 * - Email: User's email address (nullable for flexibility)
 * - IsActive: Soft delete flag (false = deactivated)
 * 
 * AUTH0 MANAGED (not in database):
 * - CreatedAt, UpdatedAt, LastLogin (timestamps)
 * - Roles (e.g., "arcade:CompanyAdmin")
 * - EmailVerified (boolean)
 * - Password (hashed)
 * 
 * NAME HANDLING:
 * - Name fields (FirstName, LastName) are defined in derived classes
 * - Different user types may have different name requirements
 * - Combined as "{FirstName} {LastName}" for Auth0 username
 * 
 * USER ROLES:
 * - NewbringerAdmin (full system access)
 * - CompanyAdmin (company-level management)
 * - LocationAdmin (location-level management)
 * - LocationOperator (day-to-day operations)
 * - RegisteredUser (regular players/customers)
 * btw bro, this serves as the foundation for the user hierarchy.
 */
public class SystemUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string ExternalId { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<CompanyAdmin> CompanyAdmins { get; set; } = new HashSet<CompanyAdmin>();
}