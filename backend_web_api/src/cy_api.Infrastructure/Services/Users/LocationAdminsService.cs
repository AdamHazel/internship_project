using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Services.Users;

// Service for managing LocationAdmin database operations
public class LocationAdminsService 
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LocationAdminsService> _logger;

    public LocationAdminsService(ApplicationDbContext context, ILogger<LocationAdminsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /*// Creates LocationAdmin in database after Auth0 user creation
    // CompanyId is derived from Location if locationId is provided
    public async Task<LocationAdmin> CreateLocationAdminAsync(
        string externalId,
        string email,
        Guid? locationId)
    {
        Guid companyId;
        
        // If locationId is provided, get companyId from Location
        if (locationId.HasValue)
        {
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == locationId.Value);
            
            if (location == null)
            {
                throw new InvalidOperationException($"Location with ID {locationId} not found");
            }
            
            companyId = location.CompanyId;
        }
        else
        {
            // LocationAdmin must have either a location or explicit companyId
            throw new InvalidOperationException("LocationAdmin must be associated with a Location");
        }

        var admin = new LocationAdmin
        {
            ExternalId = externalId,
            Email = email,
            CompanyId = companyId,
            LocationId = locationId,
            IsActive = true
        };

        _context.LocationAdmins.Add(admin);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Created LocationAdmin {AdminId} for Company {CompanyId} with Auth0 ID {ExternalId}",
            admin.Id, companyId, externalId);

        return admin;
    }

    // Gets a single LocationAdmin by ID with Location and Company navigation properties
    public async Task<LocationAdmin?> GetLocationAdminByIdAsync(Guid id)
    {
        return await _context.LocationAdmins
            .Include(a => a.Location)
            .Include(a => a.Company)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // Gets all active LocationAdmins with navigation properties
    public async Task<IEnumerable<LocationAdmin>> GetAllLocationAdminsAsync()
    {
        // Return all admins to front end
        return await _context.LocationAdmins
            .Include(a => a.Location)
            .Include(a => a.Company)
            .ToListAsync();
    }

    public async Task<LocationAdmin> UpdateLocationAdminAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        Guid? locationId,
        bool? isActive)
    {
        var admin = await _context.LocationAdmins
            .Include(a => a.Location)
            .Include(a => a.Company)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (admin == null)
        {
            throw new InvalidOperationException($"LocationAdmin with ID {id} not found");
        }

        // Update only non-null fields (names are handled in Auth0 by controller)
        if (email != null) admin.Email = email;
        if (locationId.HasValue) admin.LocationId = locationId.Value;
        if (isActive.HasValue) admin.IsActive = isActive.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated LocationAdmin {AdminId}", id);

        return admin;
    }

    // Deletes a LocationAdmin from database
    public async Task DeleteLocationAdminAsync(Guid id)
    {
        var admin = await _context.LocationAdmins.FindAsync(id);
        if (admin != null)
        {
            _context.LocationAdmins.Remove(admin);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted LocationAdmin {AdminId}", id);
        }
    }*/
}
