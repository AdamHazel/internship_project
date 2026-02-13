using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

/*
 * Orchestration service for CompanyAdmin management
 * Coordinates Auth0 + Database operations
 * Controllers should ONLY use this service
 */
public interface ICompanyAdminManagementService
{
    /*
     * Creates CompanyAdmin with invitation flow:
     * 1. Create in Auth0 without password
     * 2. Create in database
     * 3. Send invitation email
     */
    Task<CompanyAdmin> CreateCompanyAdminAsync(
        string firstName, 
        string lastName, 
        string email, 
        Guid companyId, 
        string invitationResultUrl);
    
    // Gets CompanyAdmin by ID (database + Auth0 data)
    Task<CompanyAdmin?> GetCompanyAdminByIdAsync(Guid id);
    
    // Gets all CompanyAdmins (database + Auth0 data)
    Task<IEnumerable<CompanyAdmin>> GetAllCompanyAdminsAsync();
    
    // Updates CompanyAdmin in Auth0 + database
    Task<CompanyAdmin> UpdateCompanyAdminAsync(
        Guid id, 
        string? firstName, 
        string? lastName, 
        string? email, 
        bool? isActive);
    
    // Deletes CompanyAdmin from Auth0 + database
    Task DeleteCompanyAdminAsync(Guid id);
}
