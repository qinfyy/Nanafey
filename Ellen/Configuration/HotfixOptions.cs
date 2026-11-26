namespace Ellen.Configuration;

public sealed class HotfixOptions
{
    public const string SectionName = "Hotfix";
    public string Path { get; init; } = "hotfix.json";
    public bool AutoFetch { get; init; } = true;
    public string GatewayProxyUrl { get; init; } = "https://proxy1.neonteam.dev/";
    public int RefreshIntervalSeconds { get; init; } = 600;
    public int RetryIntervalSeconds { get; init; } = 60;
    public int RequestTimeoutSeconds { get; init; } = 15;
    public static HotfixOptions FromConfiguration(IConfiguration configuration, string contentRoot)
    {
        var options = configuration.GetSection(SectionName).Get<HotfixOptions>() ?? new();
        if (string.IsNullOrWhiteSpace(options.Path) || options.RefreshIntervalSeconds < 1 || options.RetryIntervalSeconds < 1 || options.RequestTimeoutSeconds is < 1 or > 120)
            throw new InvalidOperationException("Hotfix 路径或获取间隔配置无效。");
        if (options.GatewayProxyUrl.Length > 0 && (!Uri.TryCreate(options.GatewayProxyUrl, UriKind.Absolute, out var proxy) ||
            proxy.Scheme is not ("http" or "https") || proxy.Query.Length != 0 || proxy.Fragment.Length != 0 || proxy.UserInfo.Length != 0))
            throw new InvalidOperationException("Hotfix.GatewayProxyUrl 必须是 HTTP/HTTPS 基地址，留空则直连官方网关。");
        return new() { Path = System.IO.Path.GetFullPath(options.Path, contentRoot), AutoFetch = options.AutoFetch, GatewayProxyUrl = options.GatewayProxyUrl,
            RefreshIntervalSeconds = options.RefreshIntervalSeconds, RetryIntervalSeconds = options.RetryIntervalSeconds, RequestTimeoutSeconds = options.RequestTimeoutSeconds };
    }
}
