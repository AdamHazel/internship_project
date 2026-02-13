using cy_api.Domain.Models.Games;

namespace cy_api.Domain.Interfaces.Games;

public interface IGameCreationService
{
    Game? CreateGameFromManifest(GameManifest manifest, string manifestKey, Guid basicPricePlanId);

    GameManifest CreateManifestFromFormSubmission(Guid id, string name, decimal version, string gameType,
        string location, string description, List<string> supportedArcadeModes);
}