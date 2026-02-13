using cy_api.Domain.Interfaces.Users.SystemUsers;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace cy_api.Infrastructure.Services.Users.SystemUser;

public class SystemUserPersistenceService : ISystemUserPersistenceService
{
    private readonly ApplicationDbContext _db;
    
    public SystemUserPersistenceService(ApplicationDbContext db)
    {
        _db = db;
    }

    private Domain.Models.Users.SystemUser _emptyUser()
    {
        return new Domain.Models.Users.SystemUser
        {
            Id = Guid.Empty,
            ExternalId = string.Empty
        };
    }

    public async Task<bool> AddSystemUserAsync(Domain.Models.Users.SystemUser systemUser, CancellationToken ct)
    {
        await _db.SystemUsers.AddAsync(systemUser, ct);
        try
        {
            var result = await _db.SaveChangesAsync(ct);
            return result > 0;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    public async Task<Domain.Models.Users.SystemUser> GetSystemUserByAuth0IdAsync(string auth0Id, CancellationToken ct)
    {
        var su = await _db.SystemUsers
            .Where(s => s.ExternalId.Equals(auth0Id))
            .FirstOrDefaultAsync(ct);

        if (su is null)
            return _emptyUser();
        
        return su;
    }

    public async Task<bool> UserExistsByAuth0IdAsync(string auth0Id, CancellationToken ct)
    {
        return  await _db.SystemUsers.AnyAsync(s => s.ExternalId.Equals(auth0Id), ct);
    }

    public async Task<Domain.Models.Users.SystemUser> GetSystemUserByIdAsync(Guid systemUserId, CancellationToken ct)
    {
        var su = await _db.SystemUsers
            .Where(s => s.Id == systemUserId)
            .FirstOrDefaultAsync(ct);

        if (su is null)
            return _emptyUser();
        return su;
    }
}