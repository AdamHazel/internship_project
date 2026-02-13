using cy_api.Domain.Interfaces.PricePlans;
using cy_api.Domain.Models.Price_Plans;
using cy_api.Domain.Records.PricePlans;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace cy_api.Infrastructure.Services.PricePlans;

public class PricePlanPersistanceService : IPricePlanPersistanceService
{
    private readonly ApplicationDbContext _db;

    public PricePlanPersistanceService(ApplicationDbContext db)
    {
        _db = db;
    }

    private async Task<BasicPricePlan?> _getPricePlan(
        Guid? id = null,
        string? name = null,
        string? description = null,
        int? price = null,
        CancellationToken ct = default)
    {
        var query = _db.BasicPricePlans.AsQueryable();

        if (id.HasValue)
            query = query.Where(x => x.Id == id.Value);

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.PricePlanName == name);

        if (!string.IsNullOrWhiteSpace(description))
            query = query.Where(x => x.PricePlanDescription == description);

        if (price.HasValue)
            query = query.Where(x => x.PriceOre == price.Value);

        return await query.SingleOrDefaultAsync(ct);
    }
    
    public async Task<ICollection<BasicPricePlanOverview>> FetchAllBasicPricePlansAsync(
        CancellationToken ct = default)
    {
        return await _db.BasicPricePlans
            .AsNoTracking()
            .Select(p => new BasicPricePlanOverview(
                p.Id,
                p.PriceOre,
                p.PricePlanName,
                p.PricePlanDescription,
                p.Editable))
            .ToHashSetAsync(ct);
    }

    public async Task<BasicPricePlanOverview> FetchBasicPricePlanByIdAsync(Guid? planId, CancellationToken ct = default)
    {
        var plan = await _getPricePlan(id: planId, ct: ct);
        
        return plan is not null ? new BasicPricePlanOverview(plan.Id, plan.PriceOre, plan.PricePlanName, plan.PricePlanDescription, plan.Editable) : new BasicPricePlanOverview(Guid.Empty, 0, String.Empty, String.Empty, false);
    }

    public async Task<bool> PricePlanNameIsUniqueDifferentIdAsync(
        Guid id,
        string pricePlanName,
        CancellationToken ct = default)
    {
        var plans = await _db.BasicPricePlans.AsNoTracking().ToListAsync(ct);
        foreach (var plan in plans)
        {
            if (plan.PricePlanName.ToLowerInvariant().Equals(pricePlanName.ToLowerInvariant()) && plan.Id != id)
                return false;
        }
        return true;
    }

    public async Task<bool> PricePlanNameIsUniqueAsync(
        string pricePlanName,
        CancellationToken ct = default)
    {
        var plans = await _db.BasicPricePlans.AsNoTracking().ToListAsync(ct);
        foreach (var plan in plans)
        {
            if (plan.PricePlanName.ToLowerInvariant().Equals(pricePlanName.ToLowerInvariant()))
                return false;
        }
        return true;
    }

    public async Task<bool> PricePlanAlreadyExistsAsync(
        Guid id,
        string name,
        string description,
        int price,
        CancellationToken ct = default)
    {
        var p = await _getPricePlan(id, name, description, price, ct);
        return p != null;
    }

    public async Task<bool> UpdatePricePlanAsync(
        Guid id,
        string name,
        string description,
        int price,
        CancellationToken ct = default)
    {
        var p = await _getPricePlan(id: id, ct: ct);

        if (p is null)
            return false;

        if (p.PricePlanName != name)
            p.PricePlanName = name;

        if (p.PricePlanDescription != description)
            p.PricePlanDescription = description;
            
        if (p.PriceOre != price)
            p.PriceOre = price;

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

    public async Task<bool> AddPricePlanAsync(BasicPricePlan b, CancellationToken ct = default)
    {
        await _db.BasicPricePlans.AddAsync(b, ct);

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

    public async Task<bool> PricePlanExistsByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.BasicPricePlans.AnyAsync(x => x.Id == id, ct);
    }

    public async Task<bool> RemovePricePlanByIdAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _db.BasicPricePlans
            .Include(pp => pp.Games)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (plan is null)
            return false;

        if (plan.Games.Count > 0)
        {
            var defaultPlan = await _getPricePlan(name: "Default Plan", ct: ct);
            if (defaultPlan is null)
                return false;
            
            if (defaultPlan.Id == plan.Id)
                return false;

            foreach (var game in plan.Games)
            {
                game.BasicPricePlanId = defaultPlan.Id;
            }
        }

        _db.BasicPricePlans.Remove(plan);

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
