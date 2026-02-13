using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Models.Users;
using cy_api.Domain.Records.CompanyAdmin;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace cy_api.Infrastructure.Services.Companies;

public class CompanyAdminPersistenceService : ICompanyAdminPersistenceService
{
    private readonly ApplicationDbContext _db;
    
    public CompanyAdminPersistenceService(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public async Task<ICollection<CompanyAdminWithExternalId>> GetConnectedAdminIdsAsync(Guid companyId, CancellationToken ct)
    {
        try
        {
            return await _db.CompanyAdmins
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId)
                .Select(c => new CompanyAdminWithExternalId(c.UserId, c.User!.ExternalId))
                .ToHashSetAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            var set = new HashSet<CompanyAdminWithExternalId>();
            set.Add(new CompanyAdminWithExternalId(Guid.Empty, string.Empty));
            return set;
        }
        catch (DbUpdateException)
        {
            var set = new HashSet<CompanyAdminWithExternalId>();
            set.Add(new CompanyAdminWithExternalId(Guid.Empty, string.Empty));
            return set;
        }
    }

    public async Task<bool> AddCompanyAdminFromExistingUserAsync(Guid companyId, Guid systemUserId, CancellationToken ct = default)
    {
        await _db.CompanyAdmins.AddAsync(new CompanyAdmin { CompanyId = companyId, UserId = systemUserId }, ct);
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

    public async Task<bool> AddCompanyAdminWithNewUserAsync(Guid companyId, SystemUser systemUser,
        CancellationToken ct = default)
    {
        var admin = new CompanyAdmin
        {
            CompanyId = companyId,
            User = systemUser 
        };

        _db.CompanyAdmins.Add(admin);

        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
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

    public async Task<bool> CompanyAdminExistsAsync(Guid companyId, Guid systemUserId, CancellationToken ct = default)
    {
        return await _db.CompanyAdmins.AnyAsync(c => c.CompanyId == companyId && c.UserId == systemUserId, ct);
    }

    public async Task<bool> RemoveCompanyAdminAsync(Guid companyId, Guid systemUserId, CancellationToken ct = default)
    {
        var admin = await _db.CompanyAdmins
            .Where(a => a.CompanyId == companyId && a.UserId == systemUserId)
            .FirstOrDefaultAsync(ct);

        if (admin is null)
            return true;

        _db.CompanyAdmins.Remove(admin);
        
        try
        {
            var result =  await _db.SaveChangesAsync(ct);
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

    public async Task<bool> UserIsACompanyAdminAsync(Guid systemUserId, CancellationToken ct = default)
    {
        return await _db.CompanyAdmins.AnyAsync(c => c.UserId == systemUserId, ct);
    }
}