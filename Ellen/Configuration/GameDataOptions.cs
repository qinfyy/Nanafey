namespace Ellen.Configuration;

public sealed class GameDataOptions
{
    public string GameDirectory { get; init; } = "";

    public static GameDataOptions FromConfiguration(IConfiguration configuration, string root)
    {
        var options = configuration.GetRequiredSection("GameData").Get<GameDataOptions>() ?? new();
        if (string.IsNullOrWhiteSpace(options.GameDirectory))
            throw new InvalidDataException("GameData:GameDirectory 不能为空。");
        string directory = Path.GetFullPath(options.GameDirectory, root);
        if (!Directory.Exists(directory)) throw new InvalidDataException($"客户端目录不存在：{directory}");
        return new() { GameDirectory = directory };
    }
}
