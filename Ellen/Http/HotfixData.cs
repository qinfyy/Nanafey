using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Ellen.Proto;

namespace Ellen.Http;

public sealed record HotfixData
{
    [JsonPropertyName("assetBundleUrl")] public string? AssetBundleUrl { get; init; } = "";
    [JsonPropertyName("asset_bundle_url_b")] public string? AssetBundleUrlAndroid { get; init; } = "";
    [JsonPropertyName("exResourceUrl")] public string? ExResourceUrl { get; init; } = "";
    [JsonPropertyName("luaUrl")] public string? LuaUrl { get; init; } = "";
    [JsonPropertyName("ifixUrl")] public string? IFixUrl { get; init; } = "";
    [JsonPropertyName("videoBundleUrl")] public string? VideoBundleUrl { get; init; } = "";
    [JsonPropertyName("luaPatchVersion")] public string? LuaPatchVersion { get; init; } = "";
    [JsonPropertyName("ifixPatchRevision")] public string? IFixPatchRevision { get; init; } = "";
    [JsonPropertyName("customMdkResVersion")] public uint CustomMdkResVersion { get; init; }
    [JsonPropertyName("customIfixVersion")] public uint CustomIFixVersion { get; init; }
    [JsonExtensionData] public Dictionary<string, JsonElement>? Extra { get; init; }
    internal bool IsUsable => (!string.IsNullOrWhiteSpace(AssetBundleUrl) || !string.IsNullOrWhiteSpace(AssetBundleUrlAndroid)) &&
        !string.IsNullOrWhiteSpace(ExResourceUrl) && !string.IsNullOrWhiteSpace(LuaUrl);
    internal bool UsableFor(string version) => IsUsable && (!string.IsNullOrWhiteSpace(AssetBundleUrl) || version.Contains("Android", StringComparison.Ordinal));
    internal void Validate()
    {
        foreach (string? value in new[] { AssetBundleUrl, AssetBundleUrlAndroid, ExResourceUrl, LuaUrl, IFixUrl, VideoBundleUrl })
            if (!string.IsNullOrEmpty(value) && (value.Length > 4096 || !Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https")))
                throw new InvalidDataException("Hotfix 中存在无效的资源 URL。");
        if (LuaPatchVersion?.Length > 128 || IFixPatchRevision?.Length > 128) throw new InvalidDataException("Hotfix 补丁版本字段过长。");
    }
    internal bool SameResources(HotfixData other) => AssetBundleUrl == other.AssetBundleUrl && AssetBundleUrlAndroid == other.AssetBundleUrlAndroid &&
        ExResourceUrl == other.ExResourceUrl && LuaUrl == other.LuaUrl && IFixUrl == other.IFixUrl && VideoBundleUrl == other.VideoBundleUrl &&
        LuaPatchVersion == other.LuaPatchVersion && IFixPatchRevision == other.IFixPatchRevision &&
        CustomMdkResVersion == other.CustomMdkResVersion && CustomIFixVersion == other.CustomIFixVersion;
    internal void Apply(GateServer gateway, string version)
    {
        gateway.BaseAssetBundleVersionUpdateUrl = version.Contains("Android", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(AssetBundleUrlAndroid)
            ? AssetBundleUrlAndroid : AssetBundleUrl ?? "";
        gateway.DesignDataBundleVersionUpdateUrl = ExResourceUrl ?? ""; gateway.EnableDesignDataBundleVersionUpdate = !string.IsNullOrWhiteSpace(ExResourceUrl);
        gateway.LuaBundleVersionUpdateUrl = LuaUrl ?? ""; gateway.IFixPatchVersionUpdateUrl = IFixUrl ?? "";
        gateway.VideoBundleVersionUpdateUrl = VideoBundleUrl ?? ""; gateway.EnableVideoBundleVersionUpdate = !string.IsNullOrWhiteSpace(VideoBundleUrl);
        gateway.LuaPatchVersion = PatchVersion(CustomMdkResVersion, LuaPatchVersion, LuaUrl);
        gateway.IFixPatchRevision = PatchVersion(CustomIFixVersion, IFixPatchRevision, IFixUrl);
    }
    private static string PatchVersion(uint custom, string? explicitVersion, string? url)
    {
        if (custom > 0) return custom.ToString(CultureInfo.InvariantCulture);
        if (!string.IsNullOrWhiteSpace(explicitVersion)) return explicitVersion;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return "";
        var match = Regex.Match(uri.Segments.LastOrDefault()?.TrimEnd('/') ?? "", @"^output_(\d+)_", RegexOptions.CultureInvariant);
        return match.Success ? match.Groups[1].Value : "";
    }
}
