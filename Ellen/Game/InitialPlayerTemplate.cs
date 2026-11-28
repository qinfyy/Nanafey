using Ellen.Database;

namespace Ellen.Game;

internal static class InitialPlayerTemplate
{
    internal const uint StarterActorId = 1000; // Nanafey
    private const uint StarterSpriteId = 270200;
    private const uint DefaultAvatarId = 51002;
    private const uint DefaultTeamSpriteCount = 8;

    internal static PlayerSaveData Create()
    {
        PlayerSaveData data = new();
        EnsureComps(data);
        return data;
    }

    internal static bool EnsureComps(PlayerSaveData data)
    {
        bool changed = data.BasicComp is null || data.CustomizationComp is null || data.RosterComp is null
            || data.ChsTeamComp is null || data.AdventureSceneComp is null || data.AdventureProgressComp is null;
        data.BasicComp ??= new() { Nickname = "Cyt", CreateTimestamp = checked((uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()) };
        data.CustomizationComp ??= new() { CurrentAvatarId = DefaultAvatarId, UnlockedAvatarIds = { DefaultAvatarId } };
        data.RosterComp ??= new() { TrainerIds = { StarterActorId }, SpriteIds = { StarterSpriteId } };
        // 首登需要索引为 0 的编队。
        data.ChsTeamComp ??= new() { TeamSpriteCount = DefaultTeamSpriteCount, Teams = { new ChsTeamEntryBin() } };
        data.AdventureSceneComp ??= new();
        data.AdventureProgressComp ??= new();
        return changed;
    }
}
