namespace Ellen.Configuration;

public sealed class GameMasterOptions
{
    public string ApiKey { get; init; } = "";
    public bool EnableInGame { get; init; } = true;
    public static GameMasterOptions FromConfiguration(IConfiguration configuration) => configuration.GetSection("GameMaster").Get<GameMasterOptions>() ?? new();
}
