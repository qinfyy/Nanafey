using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Ellen.Configuration;
using Ellen.Proto;
using Google.Protobuf;
using Microsoft.AspNetCore.WebUtilities;
using Serilog;

namespace Ellen.Http;

public sealed class HotfixService : IDisposable
{
    private const int MaximumFileBytes = 16 * 1024 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, WriteIndented = true };
    private static readonly Regex VersionPattern = new(@"^(CN|OS)(PROD|BETA)(Win|Android|iOS)\d+(?:\.\d+){2,3}$", RegexOptions.CultureInvariant);
    private readonly HotfixOptions _options = Config.Hotfix;
    private readonly HttpClient _client;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private Dictionary<string, HotfixData> _entries = new(StringComparer.Ordinal);
    private readonly Dictionary<string, long> _nextFetch = new(StringComparer.Ordinal);
    private (long Ticks, long Length) _stamp;
    public HotfixService(IHttpClientFactory factory)
    {
        _client = factory.CreateClient("hotfix"); Reload();
        Log.Information("已读取 Hotfix：{Count} 个版本，自动获取 {AutoFetch}", _entries.Count, _options.AutoFetch);
    }
    public static bool IsVersionValid(string version) => version.Length <= 128 && VersionPattern.IsMatch(version);
    public async Task<HotfixData> GetAsync(string version, string? dispatchSeed, CancellationToken cancellation)
    {
        if (!IsVersionValid(version) || dispatchSeed?.Length > 1024) throw new ArgumentException("客户端 version 或 dispatch_seed 格式无效。");
        await _gate.WaitAsync(cancellation);
        try
        {
            Reload(); HotfixData? local = Latest(version);
            // 只在 Windows 条目明确提供 Android 资源包时复用；不能直接把 Windows 包下发给 Android。
            if (local is null && version.Contains("Android", StringComparison.Ordinal))
            {
                var windows = Latest(version.Replace("Android", "Win", StringComparison.Ordinal));
                if (!string.IsNullOrWhiteSpace(windows?.AssetBundleUrlAndroid)) local = windows;
            }
            long now = Environment.TickCount64;
            if (_options.AutoFetch && !string.IsNullOrWhiteSpace(dispatchSeed) && now >= _nextFetch.GetValueOrDefault(version))
            {
                if (_nextFetch.Count >= 512) foreach (string key in _nextFetch.Where(item => item.Value < now).Select(item => item.Key).ToArray()) _nextFetch.Remove(key);
                if (_nextFetch.Count >= 512 && !_nextFetch.ContainsKey(version)) throw new InvalidOperationException("Hotfix 自动获取队列已满。");
                _nextFetch[version] = now + _options.RetryIntervalSeconds * 1000L;
                try
                {
                    HotfixData fetched = await FetchAsync(version, dispatchSeed, cancellation);
                    // 下载期间允许用户编辑文件；写入前重新加载，保留手工条目与扩展字段。
                    Reload(); var latest = Latest(version);
                    fetched = fetched with { AssetBundleUrlAndroid = version.Contains("Android", StringComparison.Ordinal) ? fetched.AssetBundleUrlAndroid
                        : latest?.AssetBundleUrlAndroid ?? "", CustomMdkResVersion = latest?.CustomMdkResVersion ?? 0,
                        CustomIFixVersion = latest?.CustomIFixVersion ?? 0, Extra = latest?.Extra };
                    if (latest is null || !latest.SameResources(fetched)) await StoreAsync(version, fetched, cancellation);
                    _nextFetch[version] = Environment.TickCount64 + _options.RefreshIntervalSeconds * 1000L; local = fetched;
                }
                catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { throw; }
                catch (Exception exception) when (exception is HttpRequestException or IOException or InvalidDataException or InvalidProtocolBufferException or
                    FormatException or OperationCanceledException or UnauthorizedAccessException or JsonException)
                {
                    Log.Warning("Hotfix {Version} 自动获取失败（{Error}），{Fallback}", version, exception.GetType().Name,
                        local is not null ? "使用匹配的本地数据" : "没有匹配的本地数据");
                }
            }
            if (local?.UsableFor(version) != true) throw new KeyNotFoundException($"未找到 {version} 的 Hotfix；请提供 dispatch_seed 或补充本地 hotfix.json。");
            return local;
        }
        finally { _gate.Release(); }
    }
    private async Task<HotfixData> FetchAsync(string version, string seed, CancellationToken cancellation)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(_options.RequestTimeoutSeconds)); cancellation = timeout.Token;
        string host = version switch
        {
            var value when value.StartsWith("CNPROD", StringComparison.Ordinal) => "prod-gf-cn-dp01.bhsr.com",
            var value when value.StartsWith("CNBETA", StringComparison.Ordinal) => "beta-release01-cn.bhsr.com",
            var value when value.StartsWith("OSPROD", StringComparison.Ordinal) => "prod-official-asia-dp01.starrails.com",
            _ => "beta-release01-asia.starrails.com"
        };
        string endpoint = _options.GatewayProxyUrl.Length == 0 ? $"https://{host}/query_gateway"
            : new Uri(new Uri(_options.GatewayProxyUrl.TrimEnd('/') + "/"), host + "/query_gateway").AbsoluteUri;
        var parameters = new Dictionary<string, string?> { ["version"] = version, ["dispatch_seed"] = seed, ["language_type"] = "1",
            ["platform_type"] = version.Contains("Android", StringComparison.Ordinal) ? "3" : version.Contains("iOS", StringComparison.Ordinal) ? "1" : "2",
            ["channel_id"] = "1", ["sub_channel_id"] = "1", ["is_need_url"] = "1", ["account_type"] = "1" };
        using var response = await _client.GetAsync(QueryHelpers.AddQueryString(endpoint, parameters), HttpCompletionOption.ResponseHeadersRead, cancellation);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength > 2 * 1024 * 1024) throw new InvalidDataException("官方 Hotfix 网关响应过大。");
        using var stream = await response.Content.ReadAsStreamAsync(cancellation); using MemoryStream content = new();
        byte[] buffer = new byte[8192];
        for (int count; (count = await stream.ReadAsync(buffer, cancellation)) != 0;)
        {
            if (content.Length + count > 2 * 1024 * 1024) throw new InvalidDataException("官方 Hotfix 网关响应过大。");
            content.Write(buffer, 0, count);
        }
        var gateway = GateServer.Parser.ParseFrom(Convert.FromBase64String(Encoding.UTF8.GetString(content.ToArray()).Trim()));
        if (gateway.Retcode != 0) throw new InvalidDataException("官方 Hotfix 网关返回错误。");
        HotfixData data = new() { AssetBundleUrl = gateway.BaseAssetBundleVersionUpdateUrl,
            AssetBundleUrlAndroid = version.Contains("Android", StringComparison.Ordinal) ? gateway.BaseAssetBundleVersionUpdateUrl : "",
            ExResourceUrl = gateway.DesignDataBundleVersionUpdateUrl, LuaUrl = gateway.LuaBundleVersionUpdateUrl, IFixUrl = gateway.IFixPatchVersionUpdateUrl,
            VideoBundleUrl = gateway.VideoBundleVersionUpdateUrl, LuaPatchVersion = gateway.LuaPatchVersion, IFixPatchRevision = gateway.IFixPatchRevision };
        data.Validate(); if (!data.IsUsable) throw new InvalidDataException("官方 Hotfix 数据缺少必要资源 URL。");
        return data;
    }
    private HotfixData? Latest(string version)
    {
        HotfixData? result = null; long suffix = -1;
        foreach (var (key, value) in _entries)
        {
            long current = Revision(key, version);
            if (current > suffix && value.UsableFor(version)) { result = value; suffix = current; }
        }
        return result;
    }
    private (long Ticks, long Length) Stamp()
    {
        FileInfo file = new(_options.Path); return file.Exists ? (file.LastWriteTimeUtc.Ticks, file.Length) : (0, 0);
    }
    private void Reload()
    {
        var stamp = Stamp(); if (stamp == _stamp) return;
        if (stamp == (0, 0)) { _entries = new(StringComparer.Ordinal); _stamp = stamp; return; }
        if (stamp.Length > MaximumFileBytes) throw new InvalidDataException("hotfix.json 文件过大。");
        using var file = File.OpenRead(_options.Path);
        var entries = JsonSerializer.Deserialize<Dictionary<string, HotfixData>>(file, JsonOptions) ?? throw new InvalidDataException("hotfix.json 不能为 null。");
        foreach (var (key, value) in entries)
        {
            if (string.IsNullOrEmpty(key) || key.Length > 160 || value is null) throw new InvalidDataException("hotfix.json 版本条目无效。");
            value.Validate();
        }
        _entries = new(entries, StringComparer.Ordinal); _stamp = stamp;
    }
    private async Task StoreAsync(string version, HotfixData data, CancellationToken cancellation)
    {
        var entries = new Dictionary<string, HotfixData>(_entries, StringComparer.Ordinal);
        long revision = entries.Keys.Select(key => Revision(key, version)).DefaultIfEmpty(-1).Max();
        string key = revision < 0 ? version : version + "-" + checked(revision + 1).ToString(CultureInfo.InvariantCulture);
        entries.Add(key, data); byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(entries, JsonOptions);
        if (bytes.Length > MaximumFileBytes) throw new InvalidDataException("hotfix.json 文件超过大小限制。");
        Directory.CreateDirectory(Path.GetDirectoryName(_options.Path)!); string temporary = _options.Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (FileStream file = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, FileOptions.WriteThrough))
            { await file.WriteAsync(bytes, cancellation); await file.FlushAsync(cancellation); file.Flush(true); }
            // 不在下载完成后覆盖编辑中的配置；下一次请求将重新读取并合并。
            cancellation.ThrowIfCancellationRequested();
            if (Stamp() != _stamp) throw new IOException("hotfix.json 在保存期间被修改。");
            if (File.Exists(_options.Path)) File.Replace(temporary, _options.Path, _options.Path + ".bak");
            else File.Move(temporary, _options.Path);
            _entries = entries; _stamp = Stamp(); Log.Information("已自动获取并保存 Hotfix {Version}", key);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    private static long Revision(string key, string version) => key == version ? 0 : key.StartsWith(version + "-", StringComparison.Ordinal) &&
        long.TryParse(key.AsSpan(version.Length + 1), NumberStyles.None, CultureInfo.InvariantCulture, out long number) ? number : -1;
    public void Dispose() { _client.Dispose(); _gate.Dispose(); }
}
