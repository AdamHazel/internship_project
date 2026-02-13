/*
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Services.Users;

/*
 * Service for managing CompanyAdmin database operations
 * Handles CRUD operations for company administrators
 #1#
public class CompanyAdminsService : ICompanyAdminsService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompanyAdminsService> _logger;

    public CompanyAdminsService(ApplicationDbContext context, ILogger<CompanyAdminsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /*
     * Creates a new CompanyAdmin in the database
     * Called after user is created in Auth0
     * FullName is stored in Auth0 as username
     #1#
    public async Task<CompanyAdmin> CreateCompanyAdminAsync(
        string externalId,
        string email, 
        Guid companyId)
    {
        // Verify Company exists
        var companyExists = await _context.Companies.AnyAsync(c => c.Id == companyId);
        if (!companyExists)
        {
            throw new InvalidOperationException($"Company with ID {companyId} not found");
        }

        var admin = new CompanyAdmin
        {
            ExternalId = externalId,
            Email = email,
            CompanyId = companyId,
            IsActive = true
        };

        _context.CompanyAdmins.Add(admin);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created CompanyAdmin {AdminId} for Company {CompanyId} with Auth0 ID {ExternalId}", 
            admin.Id, companyId, externalId);

        return admin;
    }

    /*
     * Gets a single CompanyAdmin by internal database ID
     * Includes Company navigation property for OrganizationName access
     #1#
    public async Task<CompanyAdmin?> GetCompanyAdminByIdAsync(Guid id)
    {
        return await _context.CompanyAdmins
            .Include(a => a.Company) // Load Company for OrganizationName
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    /*
     * Gets all CompanyAdmins (for admin dashboard)
     * Includes Company navigation property for OrganizationName access
     #1#
    public async Task<IEnumerable<CompanyAdmin>> GetAllCompanyAdminsAsync()
    {
        // Return ALL admins (active and inactive) to front end
        return await _context.CompanyAdmins
            .Include(a => a.Company)
            .ToListAsync();
    }

    /*
     * Updates CompanyAdmin (partial updates via nullable params)
     * Names are updated in Auth0 by controller
     #1#
    public async Task<CompanyAdmin> UpdateCompanyAdminAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        bool? isActive)
    {
        var admin = await _context.CompanyAdmins
            .Include(a => a.Company)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (admin == null)
        {
            throw new InvalidOperationException($"CompanyAdmin with ID {id} not found");
        }

        // Update only non-null fields (names are handled in Auth0 by controller)
        if (email != null) admin.Email = email;
        if (isActive.HasValue) admin.IsActive = isActive.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated CompanyAdmin {AdminId}", id);

        return admin;
    }

    /*
     * Deletes a CompanyAdmin from database
     * Note: Should also delete from Auth0 (handled in controller)
     #1#
    public async Task DeleteCompanyAdminAsync(Guid id)
    {
        var admin = await _context.CompanyAdmins.FindAsync(id);
        if (admin != null)
        {
            _context.CompanyAdmins.Remove(admin);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted CompanyAdmin {AdminId}", id);
        }
    }
}
*/
