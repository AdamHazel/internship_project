namespace cy_api.Api.DTO.Games.FormSubmissions;

public record AddGameFormSubmission(
    string Name,
    decimal Version,
    string GameType,
    string Description,
    string Location,
    string PricePlanId,
    List<string> SupportedArcadeModes
    );