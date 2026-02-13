using System.Collections.Generic;
using System.Text.Json.Serialization;
using cy_api.Api.DTO.PricePlans;
using cy_api.Domain.Models.Games;

namespace cy_api.Api.DTO.Games;

public sealed record GameCompleteInformationDto(
    [property: JsonPropertyName("id")]
    Guid Id,

    [property: JsonPropertyName("name")]
    string Name,

    [property: JsonPropertyName("version")]
    decimal Version,

    [property: JsonPropertyName("game_type")]
    string GameType,

    [property: JsonPropertyName("description")]
    string Description,

    [property: JsonPropertyName("location")]
    string Location,

    [property: JsonPropertyName("images")]
    GameImagesDto Images,

    [property: JsonPropertyName("videos")]
    IReadOnlyList<string> Videos,

    [property: JsonPropertyName("supported_arcade_modes")]
    IReadOnlyList<string> SupportedArcadeModes,

    [property: JsonPropertyName("other_information")]
    IReadOnlyDictionary<string, object> OtherInformation,
    
    BasicPricePlanOverviewDto? BasicPricePlanOverview
);

public sealed record GameImagesDto(
    [property: JsonPropertyName("main")]
    string? Main,

    [property: JsonPropertyName("other")]
    IReadOnlyList<string> Other
);