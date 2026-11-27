namespace Ellen.Configuration;

public sealed class ServerOptions
{
    public const string SectionName = "Server";
    public int HttpPort { get; init; } = 21000;
    public int GamePort { get; init; } = 24088;
    public string AdvertiseHost { get; init; } = "127.0.0.1";
    public int AdvertisePort { get; init; } = 24088;
    public string AdvertiseIpv6 { get; init; } = string.Empty;
    public string Region { get; init; } = "nexusanima_local";
    public string RegionTitle { get; init; } = "Nanafey";
    public string SdkEnv { get; init; } = "2";
    public string ClientVersion { get; init; } = "CNCBWindows0.75.2";
    public string TimeZone { get; init; } = "China Standard Time";
    public int MaxFrameBytes { get; init; } = 16 * 1024 * 1024;
    public int IdleTimeoutSeconds { get; init; } = 120;
    public int SaveIntervalSeconds { get; init; } = 60;
    public int MaxSessions { get; init; } = 1024;
    public int MaxPendingBytes { get; init; } = 64 * 1024 * 1024;
    public int KcpIntervalMs { get; init; } = 10;
    public int KcpMtu { get; init; } = 1400;
    public int KcpWindow { get; init; } = 256;
    public string PublicHttpUrl => $"http://{(AdvertiseHost.Contains(':') ? $"[{AdvertiseHost}]" : AdvertiseHost)}:{HttpPort}";

    public static ServerOptions FromConfiguration(IConfiguration configuration)
    {
        ServerOptions options = configuration.GetRequiredSection(SectionName).Get<ServerOptions>() ?? new();
        if (new[] { options.HttpPort, options.GamePort, options.AdvertisePort }.Any(port => port is < 1 or > 65535)
            || options.HttpPort == options.GamePort)
            throw new InvalidOperationException("HTTP/KCP 端口无效或冲突");
        if (string.IsNullOrWhiteSpace(options.AdvertiseHost) || string.IsNullOrWhiteSpace(options.Region))
            throw new InvalidOperationException("AdvertiseHost 和 Region 不能为空");
        if (string.IsNullOrWhiteSpace(options.RegionTitle) || string.IsNullOrWhiteSpace(options.SdkEnv))
            throw new InvalidOperationException("RegionTitle 和 SdkEnv 不能为空");
        if (options.MaxFrameBytes < 4096 || options.MaxFrameBytes > 32 * 1024 * 1024 || options.IdleTimeoutSeconds < 1 || options.SaveIntervalSeconds < 1)
            throw new InvalidOperationException("帧长度与超时配置无效");
        if (options.MaxSessions < 1 || options.MaxPendingBytes < options.MaxFrameBytes || options.MaxPendingBytes > 256 * 1024 * 1024 || options.KcpIntervalMs is < 1 or > 100 ||
            options.KcpMtu is < 576 or > 1400 || options.KcpWindow is < 32 or > 4096) throw new InvalidOperationException("KCP 配置无效");
        return options;
    }
}
