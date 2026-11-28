using System.Net;
using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Ellen.Configuration;
using Serilog;

namespace Ellen.Http;

public static class DispatchEndpoints
{
    private const string ClientVersion = "CNCBWindows0.75.2";
    private const string CdnClientName = "HotfixCdn";
    private const string CdnHost = "autopatchcn.bhyyjl.com";
    private const string CdnRoutePrefix = "/cdn/" + CdnHost;
    private static readonly string[] ResourceRoots = ["resource", "design_data", "ifix", "audio", "video", "ini"];
    private static readonly string[] RequestHeaders = ["Range", "If-Range", "If-None-Match", "If-Modified-Since", "If-Match", "If-Unmodified-Since", "Accept", "Accept-Encoding"];
    private static readonly string[] ResponseHeaders = ["Content-Type", "Content-Length", "Content-Encoding", "Content-Range", "Content-Language", "Cache-Control", "ETag", "Last-Modified", "Accept-Ranges", "Expires", "Vary", "Date", "Age"];

    public static void AddDispatchServices(this IServiceCollection services) => services.AddHttpClient(CdnClientName, client =>
    {
        client.Timeout = Timeout.InfiniteTimeSpan;
    }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
    {
        AllowAutoRedirect = false, AutomaticDecompression = DecompressionMethods.None, UseCookies = false,
        ConnectTimeout = TimeSpan.FromSeconds(15), PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    });

    public static void MapDispatchEndpoints(this WebApplication app)
    {
        ServerOptions server = Config.Server;
        if (!string.Equals(ClientVersion, server.ClientVersion, StringComparison.Ordinal))
            throw new InvalidDataException($"Dispatch 内置快照仅支持 {ClientVersion}，必须与 Server:ClientVersion 一致。");
        AbcProtoSerializer serializer = new();
        Dispatch dispatch = new() { ErrorCode = Retcode.RetSucc };
        dispatch.RegionList.Add(new Region
        {
            RegionName = server.Region, Title = server.RegionTitle, SdkEnv = server.SdkEnv,
            DispatchUrl = server.PublicHttpUrl + "/query_gateserver",
            BackupDispatchUrl = server.PublicHttpUrl + "/query_gateserver"
        });
        Gateserver gateserver = new()
        {
            ErrorCode = Retcode.RetSucc,
            RegionName = server.Region,
            Ip = server.AdvertiseHost,
            Port = (uint)server.AdvertisePort,
            B02FC759D25EE654 = true,
            UseTcp = false,
            ResourceUrl = RewriteCdnUrl("https://autopatchcn.bhyyjl.com/resource/v0.75_live/3173154_Release_3ed6c524a3"),
            E9720463D169FE77 = true,
            B900157C2D09AEF3 = 0,
            IFixUrl = RewriteCdnUrl("https://autopatchcn.bhyyjl.com/ifix/v0.75_live/3172780_a978cec7f5"),
            B7F7D826BB635AC2 = 0,
            FD564BDBA64DB98B = 0,
            A4018B2427980F73 = 0,
            Msg = "",
            DesignDataUrl = RewriteCdnUrl("https://autopatchcn.bhyyjl.com/design_data/v0.75_live/3172487_ebaffb967f"),
            UserAgreementUrl = "https://user.mihoyo.com/sdk/agreement.html#/user_proto?app_id=16&lang=zh-cn&channel_id=1&biz=abc_cn",
            FE9784949A519C55 = "该账号未获得「幸福测试」资格，请确认账号信息。",
            F72DBBC98F53EB22 = "",
            F669A65610FC150A = "",
            BE47DF1539BCEA79 = 0,
            A8EF36EF206CE4AF = true,
            ThirdPartyAgreementUrl = "https://user.mihoyo.com/sdk/agreement.html#/third_proto?app_id=16&lang=zh-cn&channel_id=1&biz=abc_cn",
            FBE85E1B2D106226 = 0,
            PrivacyAgreementUrl = "https://user.mihoyo.com/sdk/agreement.html#/full_priv_proto?app_id=16&lang=zh-cn&channel_id=1&biz=abc_cn",
            E68138472A9DE596 = false,
            FDE7904D098AEC95 = true,
            A338F18C834B2992 = "https://yyjl-assistant-static.mihoyo.com/web/?win_mode=fullscreen&win_direction=portrait&authkey={}&auth_appid=yyjl&authkey_ver=1&sign_type=2&over_scroll=never&use_cookie_token=true",
            E5BB7EA43AB8FBAC = 0,
            // 尚未接入 Ec2b 派生，留空以免客户端启用全帧 XOR。
            B7C6BF80486E0E2A = "",
            B6F4972058A4D2AA = false,
            AudioUrl = RewriteCdnUrl("https://autopatchcn.bhyyjl.com/audio/v0.75_live/3016146_b7dbfde7c5"),
            A1E2551C1EA4F9BD = false,
            A30C505253020E53 = "",
            F950FC8A86447A2B = false,
            TeenagerAgreementUrl = "https://user.mihoyo.com/sdk/agreement.html#/teenager_proto?app_id=16&lang=zh-cn&channel_id=1&biz=abc_cn",
            AD65525DE9DDC385 = 8,
            E6B72D9CC892F896 = false,
            VideoUrl = RewriteCdnUrl("https://autopatchcn.bhyyjl.com/video/v0.75_live/3016181_fbfedf3897"),
            E6850B8DBC1CFD83 = new()
            {
                B1DF908C46077A2E = 0,
                E86CFC0669FBB7C5 = "",
                ACA1106A0797BA4A = "",
                F581FB9130674F43 = "",
                BBC925098222C305 = "",
                BA15D12FE6EE477D = 0,
                B7E0EC27CAF51C34 = 0
            },
            E3E0B56CDE8A5AE8 = 0,
            FD292CE4BA1BB308 = false,
            IniUrl = RewriteCdnUrl("https://autopatchcn.bhyyjl.com/ini/v0.75_live/3172780_0cbaade1cd")
        };
        string regionList = Convert.ToBase64String(serializer.Serialize(dispatch));
        var envelope = DispatchSecurity.Protect(serializer.Serialize(gateserver));
        app.MapGet("/query_dispatch", () =>
        {
            Log.Information("下发区服 {Region}，SDK 环境 {SdkEnv}，详情地址 {DispatchUrl}", server.Region, server.SdkEnv,
                server.PublicHttpUrl + "/query_gateserver");
            return Results.Text(regionList, "text/plain");
        });
        app.MapGet("/query_gateserver", () =>
        {
            Log.Information("下发区服 {Region} 的 KCP 网关 {Host}:{Port}", server.Region, server.AdvertiseHost, server.AdvertisePort);
            return Results.Json(new { content = envelope.Content, sign = envelope.Sign });
        });
        app.MapMethods(CdnRoutePrefix + "/{**path}", ["GET", "HEAD"], ProxyCdnAsync);
    }

    private static bool IsAllowedCdnUpstream(Uri uri) => uri.Scheme == Uri.UriSchemeHttps
        && uri.IdnHost.Equals(CdnHost, StringComparison.OrdinalIgnoreCase) && uri.Port == 443
        && uri.UserInfo.Length == 0 && uri.Fragment.Length == 0
        && ResourceRoots.Any(root => uri.AbsolutePath.StartsWith("/" + root + "/", StringComparison.Ordinal));

    private static string RewriteCdnUrl(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) || !IsAllowedCdnUpstream(uri) || uri.Query.Length != 0)
            throw new InvalidDataException("热更地址必须是不含查询参数的固定 CDN 白名单目录。");
        return Config.Server.PublicHttpUrl + CdnRoutePrefix + uri.PathAndQuery;
    }

    private static async Task ProxyCdnAsync(HttpContext context, IHttpClientFactory clients, ILoggerFactory logs)
    {
        string path = context.Request.Path.ToUriComponent()[CdnRoutePrefix.Length..];
        if (!Uri.TryCreate("https://" + CdnHost + path + context.Request.QueryString.ToUriComponent(), UriKind.Absolute, out Uri? target)
            || !IsAllowedCdnUpstream(target))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        var logger = logs.CreateLogger("HotfixCdn");
        try
        {
            HttpClient client = clients.CreateClient(CdnClientName);
            for (int redirects = 0; redirects <= 5; redirects++)
            {
                using HttpRequestMessage request = new(new HttpMethod(context.Request.Method), target);
                foreach (string name in RequestHeaders)
                    if (context.Request.Headers.TryGetValue(name, out var values)) request.Headers.TryAddWithoutValidation(name, (IEnumerable<string>)values!);
                using CancellationTokenSource headerTimeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
                headerTimeout.CancelAfter(TimeSpan.FromSeconds(30));
                using HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, headerTimeout.Token);
                if (response.StatusCode is HttpStatusCode.MovedPermanently or HttpStatusCode.Redirect or HttpStatusCode.SeeOther
                    or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect)
                {
                    // 每次重定向仍须满足固定上游白名单。
                    Uri? location = response.Headers.Location;
                    if (redirects == 5 || location is null || !Uri.TryCreate(target, location, out Uri? next) || !IsAllowedCdnUpstream(next))
                    {
                        context.Response.StatusCode = StatusCodes.Status502BadGateway;
                        return;
                    }
                    target = next;
                    continue;
                }
                context.Response.StatusCode = (int)response.StatusCode;
                foreach (string name in ResponseHeaders)
                {
                    if (response.Headers.TryGetValues(name, out var values) || response.Content.Headers.TryGetValues(name, out values))
                        context.Response.Headers[name] = values.ToArray();
                }
                if (!HttpMethods.IsHead(context.Request.Method) && response.StatusCode is not (HttpStatusCode.NotModified or HttpStatusCode.NoContent))
                {
                    await using Stream body = await response.Content.ReadAsStreamAsync(context.RequestAborted);
                    await body.CopyToAsync(context.Response.Body, 64 * 1024, context.RequestAborted);
                }
                return;
            }
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested) { }
        catch (Exception exception) when (exception is HttpRequestException or IOException or OperationCanceledException)
        {
            // 不记录查询参数、上游请求头或凭据。
            logger.LogWarning("CDN 代理失败：{Path}，{ErrorType}", target.AbsolutePath, exception.GetType().Name);
            if (context.Response.HasStarted) context.Abort();
            else
            {
                context.Response.Clear();
                context.Response.StatusCode = exception is OperationCanceledException ? StatusCodes.Status504GatewayTimeout : StatusCodes.Status502BadGateway;
            }
        }
    }
}
