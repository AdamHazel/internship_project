using System.Text.Json.Serialization;

namespace cy_api.Domain.Models.Games;

public sealed class GameManifest
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
        
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("version")]
    public decimal Version { get; set; }

    [JsonPropertyName("game_type")]
    public string GameType { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("location")]
    public string Location { get; set; } = "";
    
    [JsonPropertyName("images")]
    public GameImages Images { get; set; } = new();

    [JsonPropertyName("videos")]
    public List<string> Videos { get; set; } = new();

    [JsonPropertyName("supported_arcade_modes")]
    public List<string> SupportedArcadeModes { get; set; } = new();

    [JsonPropertyName("other_information")]
    public Dictionary<string, object> OtherInformation { get; set; } = new();
}

public sealed class GameImages
{
    [JsonPropertyName("main")]
    public string? Main { get; set; }
    
    [JsonPropertyName("other")]
    public List<string> Other { get; set; } = new();
}