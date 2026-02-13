using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Models.Games;

namespace cy_api.Domain.Services.Games;

public class GameCreationService : IGameCreationService
{
    public Game? CreateGameFromManifest(GameManifest manifest, string manifestKey, Guid basicPricePlanId)
    {
        if (!GameTypeHelper.GameTypeIsValid(manifest.GameType))
            return null;

        var game = new Game
        {
            Id = manifest.Id,
            ManifestKey = manifestKey,
            BasicPricePlanId = basicPricePlanId
        };

        return game;
    }

    public GameManifest CreateManifestFromFormSubmission(Guid id, string name, decimal version, string gameType, string location,
        string description,  List<string> supportedArcadeModes)
    {
        var newManifest = new GameManifest
        {
            Id = id,
            Name = name,
            Version = version,
            GameType = gameType,
            Location = location,
            Description = description,
            SupportedArcadeModes = supportedArcadeModes
        };
        return newManifest;
    }
}