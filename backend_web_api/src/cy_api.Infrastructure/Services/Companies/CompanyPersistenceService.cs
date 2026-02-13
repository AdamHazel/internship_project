using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Models.Company;
using cy_api.Domain.Records.Companies;
using cy_api.Domain.Records.Location;
using cy_api.Domain.Services.Helpers;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace cy_api.Infrastructure.Services.Companies;

public class CompanyPersistenceService : ICompanyPersistenceService
{
    private readonly ApplicationDbContext _db;

    public CompanyPersistenceService(ApplicationDbContext db)
    {
        _db = db;
    }

    private async Task<Company?> _getCompany(Guid? id = null, string? name = null, 
        string? contactEmail = null, CancellationToken ct = default)
    {
        var query = _db.Companies.AsQueryable();
        if (id.HasValue)
            query = query.Where(c => c.Id == id.Value);
        
        if (!string.IsNullOrEmpty(name))
            query = query.Where(c => c.Name.Equals(name));
        
        if (!string.IsNullOrEmpty(contactEmail))
            query = query.Where(c => c.ContactEmail.Equals(contactEmail));
        
        return await  query.FirstOrDefaultAsync(ct);
        
    }
    
    public async Task<bool> AddCompanyAsync(Company c, CancellationToken ct = default)
    {
        await _db.Companies.AddAsync(c, ct);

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

    public async Task<bool> CompanyExistsByIdAsync(Guid id, CancellationToken ct = default)
    {
        return  await _db.Companies.AnyAsync(c => c.Id == id, ct);
    }

    public async Task<bool> CompanyExistsByNameAsync(string name, CancellationToken ct = default)
    {
        var n = name.RemoveMultipleSpacesRegex();
        return await _db.Companies.AnyAsync(c => c.Name.ToLower().Equals(n.ToLower()), ct);
    }

    public async Task<ICollection<CompanyInformation>> GetAllCompaniesAsync(CancellationToken ct = default)
    {
        var result = new HashSet<CompanyInformation>();
        var companies = await _db.Companies
            .Include(c => c.Locations)
            .Include(c => c.CompanyAdmins)
            .AsNoTracking()
            .ToListAsync(ct);

        foreach (var c in companies)
        {
            var locations = c.Locations
                .Select(l => new LocationSimpleInformation(l.Id, l.Name))
                .ToHashSet();
            var companyAdminIds = c.CompanyAdmins
                .Select(ca => ca.UserId)
                .ToHashSet();
            var companyInfo = new CompanyInformation(c.Id, c.Name, c.ContactEmail, c.UpdatedAt, c.Locations.Count(), locations);
            result.Add(companyInfo);
        }
        
        return result;
    }

    public async Task<ICollection<CompanyId>> GetAllCompanyIdsAsync(CancellationToken ct = default)
    {
        return await _db.Companies
            .AsNoTracking()
            .Select(company => new CompanyId(company.Id))
            .ToListAsync(ct);
    }

    public async Task<bool> RemoveCompanyByIdAsync(Guid id, CancellationToken ct = default)
    {
        var company = await _getCompany(id: id, ct: ct);
        if (company is null)
            return true;

        _db.Companies.Remove(company);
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

    public async Task<bool> UpdateCompanyInformationAsync(Guid id, string name, string contactEmail, CancellationToken ct = default)
    {
        var c = await _getCompany(id: id, ct: ct);

        if (c is null)
            return false;

        bool updateHasHappened = false;

        if (c.Name != name)
        {
            c.Name = name;
            updateHasHappened = true;
        }

        if (c.ContactEmail != contactEmail)
        {
            c.ContactEmail = contactEmail;
            updateHasHappened = true;
        }

        if (!updateHasHappened)
            return false;
        
        c.UpdatedAt = DateTime.UtcNow;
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
}