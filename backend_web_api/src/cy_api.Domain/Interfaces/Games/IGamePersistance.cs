using cy_api.Domain.Models.Games;
using cy_api.Domain.Records.Games;

namespace cy_api.Domain.Interfaces.Games;

public interface IGamePersistanceService
{
    Task<ICollection<GameDataSimple>> GetAllGamesAsync(CancellationToken ct = default);
    Task<GameDataSimple> GetGameByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> RemoveGameByIdAsync(Guid gameId, CancellationToken ct = default);
    
    /// <summary>
    /// Used to check if a game with the given id already exists
    /// </summary>
    /// <param name="gameId" >Game id as a Guid</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>True if a game with the given id already exists or False if a game with the given id does not exist</returns>
    Task<bool> GameExistsAsync(Guid gameId, CancellationToken ct = default);
    
    /// <summary>
    /// Updates connected game price plan
    /// </summary>
    /// <param name="gameId">Game id as Guid</param>
    /// <param name="pricePlanId">Price plan id as Guid</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns></returns>
    Task<bool> UpdateGamePricePlan(Guid gameId, Guid pricePlanId, CancellationToken ct = default);
    
    /// <summary>
    /// Adds game to database
    /// </summary>
    /// <param name="g">Game to add to database</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns></returns>
    Task<bool> AddGameAsync(Game g, CancellationToken ct = default);
}