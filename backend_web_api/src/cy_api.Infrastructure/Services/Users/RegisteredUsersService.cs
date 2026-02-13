using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Services.Users;

/*
 * Service for managing RegisteredUser entities in the database
 * Only handles database operations - Auth0 operations are done in the controller
 */
public class RegisteredUsersService 
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<RegisteredUsersService> _logger;

    public RegisteredUsersService(
        ApplicationDbContext db,
        ILogger<RegisteredUsersService> logger)
    {
        _db = db;
        _logger = logger;
    }

    /*// Gets all registered users from database
    public async Task<IEnumerable<RegisteredUser>> GetAllRegisteredUsersAsync()
    {
        return await _db.RegisteredUsers.ToListAsync();
    }

    // Gets a single registered user by ID
    public async Task<RegisteredUser?> GetRegisteredUserByIdAsync(Guid id)
    {
        return await _db.RegisteredUsers.FindAsync(id);
    }

    /*
     * Creates a new RegisteredUser in the database
     * The externalAuthId comes from Auth0 after user creation there
     #1#
    public async Task<RegisteredUser> CreateRegisteredUserAsync(string externalAuthId, string name, string? email)
    {
        var user = new RegisteredUser
        {
            Id = Guid.NewGuid(),
            ExternalId = externalAuthId,
            Email = email,
            IsActive = true
        };

        _db.RegisteredUsers.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Created RegisteredUser {UserId} ({Name}) with Auth0 ID {Auth0Id}", 
            user.Id, name, externalAuthId);

        return user;
    }

    // Activates or deactivates a user (soft delete)
    public async Task<RegisteredUser> SetRegisteredUserActiveStatusAsync(Guid id, bool isActive)
    {
        var user = await _db.RegisteredUsers.FindAsync(id)
            ?? throw new KeyNotFoundException($"RegisteredUser with ID {id} not found");

        user.IsActive = isActive;
        await _db.SaveChangesAsync();

        _logger.LogInformation("{Action} RegisteredUser {UserId}", 
            isActive ? "Activated" : "Deactivated", id);

        return user;
    }

    // Hard deletes a user from database
    public async Task DeleteRegisteredUserAsync(Guid id)
    {
        var user = await _db.RegisteredUsers.FindAsync(id)
            ?? throw new KeyNotFoundException($"RegisteredUser with ID {id} not found");

        _db.RegisteredUsers.Remove(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Deleted RegisteredUser {UserId}", id);
    }*/
}
