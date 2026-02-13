using cy_api.Domain.Enums;
using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Records.Games;

namespace cy_api.Domain.Services.Games;

public static class GameTypeHelper
{
    public static ICollection<GameType> GetGameTypes()
    {
        var types = Enum.GetValues(typeof(GameTypeEnum)).Cast<GameTypeEnum>();
        var result = new HashSet<GameType>();
        int count = 0;

        foreach (var t in types)
            result.Add(new GameType(count++, t.ToString().ToLower()));
        
        return result;
    }

    public static bool GameTypeIsValid(string gt)
    {
        try
        {
            Enum.Parse<GameTypeEnum>(gt, true);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
    public static GameTypeEnum StringToEnum(string type)
    {
        return Enum.Parse<GameTypeEnum>(type, true);
    }
}