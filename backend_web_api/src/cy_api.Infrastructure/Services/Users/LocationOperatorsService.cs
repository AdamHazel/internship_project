using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Services.Users;

// Service for managing LocationOperator database operations
public class LocationOperatorsService 
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LocationOperatorsService> _logger;

    public LocationOperatorsService(ApplicationDbContext context, ILogger<LocationOperatorsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /*// Creates LocationOperator after Auth0 user creation
    // CompanyId auto-derived from location
    public async Task<LocationOperator> CreateLocationOperatorAsync(
        string externalId,
        string email,
        Guid locationId)
    {
        // Verify Location exists and get its CompanyId
        var location = await _context.Locations
            .FirstOrDefaultAsync(l => l.Id == locationId);

        if (location == null)
        {
            throw new InvalidOperationException($"Location with ID {locationId} not found");
        }

        var operator_ = new LocationOperator
        {
            ExternalId = externalId,
            Email = email,
            LocationId = locationId,
            CompanyId = location.CompanyId, // Derived from location
            IsActive = true
        };

        _context.LocationOperators.Add(operator_);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Created LocationOperator {OperatorId} for Location {LocationId} with Auth0 ID {ExternalId}",
            operator_.Id, locationId, externalId);

        return operator_;
    }

    // Gets a single LocationOperator by ID with Location and Company navigation properties
    public async Task<LocationOperator?> GetLocationOperatorByIdAsync(Guid id)
    {
        return await _context.LocationOperators
            .Include(o => o.Location)
            .Include(o => o.Company)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    // Gets all active LocationOperators with navigation properties
    public async Task<IEnumerable<LocationOperator>> GetAllLocationOperatorsAsync()
    {
        // Return all operators
        return await _context.LocationOperators
            .Include(o => o.Location)
            .Include(o => o.Company)
            .ToListAsync();
    }

    // Updates LocationOperator (partial updates via nullable params)
    // Names are updated in Auth0 by controller
    public async Task<LocationOperator> UpdateLocationOperatorAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        Guid? locationId,
        bool? isActive)
    {
        var operator_ = await _context.LocationOperators
            .Include(o => o.Location)
            .Include(o => o.Company)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (operator_ == null)
        {
            throw new InvalidOperationException($"LocationOperator with ID {id} not found");
        }

        // Update only non-null fields (names are handled in Auth0 by controller)
        if (email != null) operator_.Email = email;
        if (locationId.HasValue) operator_.LocationId = locationId.Value;
        if (isActive.HasValue) operator_.IsActive = isActive.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated LocationOperator {OperatorId}", id);

        return operator_;
    }

    // Deletes a LocationOperator from database
    public async Task DeleteLocationOperatorAsync(Guid id)
    {
        var operator_ = await _context.LocationOperators.FindAsync(id);
        if (operator_ != null)
        {
            _context.LocationOperators.Remove(operator_);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted LocationOperator {OperatorId}", id);
        }
    }*/
}
