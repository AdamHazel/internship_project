using System.Text.Json;
using cy_api.Domain.Models.Games;
using cy_api.Infrastructure.Interfaces.Helpers;

namespace cy_api.Infrastructure.Services.Helpers;

public static class JsonToObject
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
    };
    
    public static T? JsonToObjectConvert<T>(string json) where T : class
    {
        if (String.IsNullOrWhiteSpace(json))
            return null;
        
        try
        {
            var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
            return result;
        }
        catch(JsonException)
        {
            return null;
        }
        catch(NotSupportedException)
        {
            return null;
        }
    }
    
    public static string? ObjectToJsonConvert<T>(T obj) where T : class
    {
        try
        {
            return JsonSerializer.Serialize(obj, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }
}