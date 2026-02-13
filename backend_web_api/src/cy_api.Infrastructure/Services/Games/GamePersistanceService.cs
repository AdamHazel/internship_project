using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Models.Games;
using cy_api.Domain.Records.Games;
using cy_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace cy_api.Infrastructure.Services.Games;

public class GamePersistanceService : IGamePersistanceService
{
    private readonly ApplicationDbContext _db;

    public GamePersistanceService(ApplicationDbContext db)
    {
        _db = db;
    }

    private async Task<Game?> _getGame(Guid? id = null, string? manifestKey = null,
        CancellationToken ct = default)
    {
        var query = _db.Games.AsQueryable();
        
        if (id.HasValue)
            query = query.Where(g => g.Id == id.Value);
        
        if (!string.IsNullOrEmpty(manifestKey))
            query = query.Where(g => g.ManifestKey == manifestKey);
        
        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<ICollection<GameDataSimple>> GetAllGamesAsync(CancellationToken ct = default)
    {
        return await _db.Games
            .AsNoTracking()
            .Select(g => new GameDataSimple(g.Id, g.ManifestKey, g.BasicPricePlanId))
            .ToHashSetAsync(ct);
    }

    public async Task<GameDataSimple> GetGameByIdAsync(Guid id, CancellationToken ct = default)
    {
        var game = await _getGame(id: id, ct: ct);
        
        return game != null ?  new GameDataSimple(game.Id, game.ManifestKey, game.BasicPricePlanId) : new  GameDataSimple(Guid.Empty, string.Empty, Guid.Empty);
    }

    
    public async Task<bool> GameExistsAsync(Guid gameId, CancellationToken ct = default)
    {
        return await _db.Games.AnyAsync(g => g.Id == gameId, ct);
    }

    public async Task<bool> RemoveGameByIdAsync(Guid gameId, CancellationToken ct = default)
    {
        var game = await _getGame(id: gameId, ct: ct);
        if (game is null)
            return true;
        
        _db.Games.Remove(game);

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

    public async Task<bool> UpdateGamePricePlan(Guid gameId, Guid pricePlanId, CancellationToken ct = default)
    {
        var g = await _getGame(id: gameId, ct: ct);
        
        if  (g is null)
            return false;

        g.BasicPricePlanId = pricePlanId;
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

    public async Task<bool> AddGameAsync(Game g, CancellationToken ct = default)
    {
        await _db.Games.AddAsync(g, ct);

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