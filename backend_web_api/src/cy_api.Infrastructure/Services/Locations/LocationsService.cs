using cy_api.Domain.Interfaces.Locations;
using cy_api.Domain.Models.Locations;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Services.Locations;

// Service for managing Location database operations
// Locations are NOT users - no Auth0 integration here
public class LocationsService 
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LocationsService> _logger;

    public LocationsService(ApplicationDbContext context, ILogger<LocationsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /*
     * Creates a new Location in the database
     * MUST have at least one admin assigned
     * Links existing admins to the location
     */
    /*public async Task<Location> CreateLocationAsync(
        string name,
        string address,
        string city,
        string postalCode,
        string country,
        Guid companyId,
        List<Guid> locationAdminIds)
    {
        // Verify Company exists
        var companyExists = await _context.Companies.AnyAsync(c => c.Id == companyId);
        if (!companyExists)
        {
            throw new InvalidOperationException($"Company with ID {companyId} not found");
        }

        // Verify at least one admin
        if (locationAdminIds == null || locationAdminIds.Count == 0)
        {
            throw new InvalidOperationException("Location must have at least one admin");
        }

        var location = new Location
        {
            Name = name,
            Address = address,
            City = city,
            PostalCode = postalCode,
            Country = country,
            CompanyId = companyId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Locations.Add(location);
        await _context.SaveChangesAsync();

        // Assign admins to this location
        var admins = await _context.LocationAdmins
            .Where(a => locationAdminIds.Contains(a.Id))
            .ToListAsync();

        foreach (var admin in admins)
        {
            admin.LocationId = location.Id;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Created Location {LocationId} ({Name}) for Company {CompanyId} with {AdminCount} admin(s)",
            location.Id, name, companyId, admins.Count);

        return location;
    }*/

    // Gets a single Location by ID with all navigation properties
    public async Task<Location?> GetLocationByIdAsync(Guid id)
    {
        return await _context.Locations
            .Include(l => l.Company)
            .Include(l => l.LocationAdmins)
            .Include(l => l.LocationOperators)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    // Gets all active Locations with navigation properties
    public async Task<IEnumerable<Location>> GetAllLocationsAsync()
    {
        // Return all locations
        return await _context.Locations
            .Include(l => l.Company)
            .Include(l => l.LocationAdmins)
            .Include(l => l.LocationOperators)
            .ToListAsync();
    }

    // Updates a Location - nullable params allow partial updates
    public async Task<Location> UpdateLocationAsync(
        Guid id,
        string? name,
        string? address,
        string? city,
        string? postalCode,
        string? country,
        bool? isActive)
    {
        var location = await _context.Locations
            .Include(l => l.Company)
            .Include(l => l.LocationAdmins)
            .Include(l => l.LocationOperators)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (location == null)
        {
            throw new InvalidOperationException($"Location with ID {id} not found");
        }

        // Update only non-null fields
        if (name != null) location.Name = name;
        if (address != null) location.Address = address;
        if (city != null) location.City = city;
        if (postalCode != null) location.PostalCode = postalCode;
        if (country != null) location.Country = country;
        if (isActive.HasValue) location.IsActive = isActive.Value;

        location.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated Location {LocationId}", id);

        return location;
    }

    // Deletes a Location from database
    public async Task DeleteLocationAsync(Guid id)
    {
        var location = await _context.Locations.FindAsync(id);
        if (location != null)
        {
            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted Location {LocationId}", id);
        }
    }
}
