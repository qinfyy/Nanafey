using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Ellen.Configuration;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Serilog;

namespace Ellen.Http;

public static class DispatchEndpoints
{
    private const string ClientVersion = "CNCBWindows0.75.2";
    private const string AutopatchRoute = "/autopatch";

    public static void MapDispatchEndpoints(this WebApplication app)
    {
        ServerOptions server = Config.Server;
        if (!string.Equals(ClientVersion, server.ClientVersion, StringComparison.Ordinal))
            throw new InvalidDataException($"Dispatch 内置快照仅支持 {ClientVersion}，必须与 Server:ClientVersion 一致。");
        string AutopatchUrl(string path) => server.PublicHttpUrl + AutopatchRoute + "/" + path;

        AbcProtoSerializer serializer = new();
        Dispatch dispatch = new() { ErrorCode = Retcode.RetSucc };
        dispatch.RegionList.Add(new Region
        {
            RegionName = server.Region,
            Title = server.RegionTitle,
            SdkEnv = server.SdkEnv,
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
            ResourceUrl = AutopatchUrl("resource/v0.75_live/3173154_Release_3ed6c524a3"),
            E9720463D169FE77 = true,
            B900157C2D09AEF3 = 0,
            IFixUrl = AutopatchUrl("ifix/v0.75_live/3172780_a978cec7f5"),
            B7F7D826BB635AC2 = 0,
            FD564BDBA64DB98B = 0,
            A4018B2427980F73 = 0,
            Msg = "",
            DesignDataUrl = AutopatchUrl("design_data/v0.75_live/3172487_ebaffb967f"),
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
            AudioUrl = AutopatchUrl("audio/v0.75_live/3016146_b7dbfde7c5"),
            A1E2551C1EA4F9BD = false,
            A30C505253020E53 = "",
            F950FC8A86447A2B = false,
            TeenagerAgreementUrl = "https://user.mihoyo.com/sdk/agreement.html#/teenager_proto?app_id=16&lang=zh-cn&channel_id=1&biz=abc_cn",
            AD65525DE9DDC385 = 8,
            E6B72D9CC892F896 = false,
            VideoUrl = AutopatchUrl("video/v0.75_live/3016181_fbfedf3897"),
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
            IniUrl = AutopatchUrl("ini/v0.75_live/3172780_0cbaade1cd")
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
        MapAutopatch(app);
    }

    private static void MapAutopatch(WebApplication app)
    {
        string directory = Path.Combine(app.Environment.ContentRootPath, "Autopatch");
        Directory.CreateDirectory(directory);
        var files = new PhysicalFileProvider(directory);
        app.Lifetime.ApplicationStopped.Register(files.Dispose);

        var contentTypes = new FileExtensionContentTypeProvider();
        contentTypes.Mappings[".patch"] = "text/x-diff";
        contentTypes.Mappings[".manifest"] = "text/cache-manifest";
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = files,
            RequestPath = AutopatchRoute,
            ContentTypeProvider = contentTypes,
            ServeUnknownFileTypes = true,
            DefaultContentType = "application/octet-stream"
        });
    }
}
