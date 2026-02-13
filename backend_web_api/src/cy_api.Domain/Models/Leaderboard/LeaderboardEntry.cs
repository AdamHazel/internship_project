using cy_api.Domain.Enums;

namespace cy_api.Domain.Models.Leaderboard;

public class LeaderboardEntry
{
    public Guid EntryId { get; set; } = Guid.NewGuid();
    public int Points {get; set;}
    public ArcadeMode ArcadeMode { get; set; }
}