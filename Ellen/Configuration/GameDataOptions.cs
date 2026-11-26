namespace Ellen.Configuration;

public sealed class GameDataOptions
{
    public string GameDirectory { get; init; } = "D:/Games/StarRail/StarRail_4.7.51";
    public uint InitialSceneEntryId { get; init; } = 2000101;
    public int[] InitialPosition { get; init; } = [];
    public bool CompleteAllMissions { get; init; } = true;
    public uint[] InitialAvatarIds { get; init; } = [];
    public static GameDataOptions FromConfiguration(IConfiguration configuration, string root)
    {
        IConfigurationSection section = configuration.GetRequiredSection("GameData");
        GameDataOptions options = section.Get<GameDataOptions>() ?? new();
        // 数组绑定会追加到已有值，默认角色只能在绑定完成后补齐。
        uint[] initialAvatarIds = section.GetSection(nameof(InitialAvatarIds)).Exists() ? options.InitialAvatarIds : [8001, 1001];
        int[] initialPosition = section.GetSection(nameof(InitialPosition)).Exists() ? options.InitialPosition
            : options.InitialSceneEntryId == 2000101 ? [99, 62, -4800] : [];
        string path = Path.GetFullPath(options.GameDirectory, root);
        if (!Directory.Exists(path)) throw new InvalidDataException($"策划资源目录不存在: {path}");
        if (initialAvatarIds.Length is < 1 or > 4 || initialAvatarIds.Distinct().Count() != initialAvatarIds.Length)
            throw new InvalidDataException($"GameData:InitialAvatarIds 必须包含 1 到 4 个不重复的角色 ID，实际读取: [{string.Join(", ", initialAvatarIds)}]");
        if (initialPosition.Length is not (0 or 3) || initialPosition.Any(value => Math.Abs((long)value) > 100000000))
            throw new InvalidDataException("GameData:InitialPosition 必须为空或包含三个有效的毫米坐标。");
        return new GameDataOptions { GameDirectory = path, InitialSceneEntryId = options.InitialSceneEntryId, InitialPosition = initialPosition,
            InitialAvatarIds = initialAvatarIds, CompleteAllMissions = options.CompleteAllMissions };
    }
}
