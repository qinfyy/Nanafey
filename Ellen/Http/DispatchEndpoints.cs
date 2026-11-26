using Ellen.Configuration;
using Ellen.Proto;
using Google.Protobuf;
using Serilog;

namespace Ellen.Http;

public static class DispatchEndpoints
{
    public static void MapDispatchEndpoints(this WebApplication app)
    {
        app.MapGet("/query_dispatch", QueryDispatch);
        app.MapGet("/query_gateway", QueryGatewayAsync);
    }
    private static IResult Base64(IMessage message) => Results.Text(Convert.ToBase64String(message.ToByteArray()), "text/plain");
    private static IResult QueryDispatch()
    {
        var server = Config.Server;
        DispatchRegionData response = new() { Retcode = 0, TopSeverRegionName = server.Region };
        response.RegionList.Add(new RegionEntry { Name = server.Region, Title = server.RegionTitle, DisplayName = server.RegionTitle,
            EnvType = "9", DispatchUrl = server.PublicHttpUrl + "/query_gateway" });
        return Base64(response);
    }
    private static async Task<IResult> QueryGatewayAsync(HttpRequest request, HotfixService hotfix)
    {
        string version = request.Query["version"].ToString();
        if (version.Length == 0) version = Config.Server.ClientVersion;
        try
        {
            var data = await hotfix.GetAsync(version, request.Query["dispatch_seed"].ToString(), request.HttpContext.RequestAborted);
            var server = Config.Server;
            GateServer response = new() { GateServerAddress = server.AdvertiseHost, Port = (uint)server.AdvertisePort, Name = server.Region,
                UseTcp = false, WatermarkEnable = false, CloseRedeemCode = true, ForbidRecharge = true,
                UserAgreementUrl = server.PublicHttpUrl + "/hkrpg/agreement", PrivacyInGameUrl = server.PublicHttpUrl + "/hkrpg/privacy" };
            data.Apply(response, version);
            // 本服游戏包为明文，不能复制官方响应中的 client_secret_key。
            return Base64(response);
        }
        catch (OperationCanceledException) when (request.HttpContext.RequestAborted.IsCancellationRequested) { throw; }
        catch (Exception exception) when (exception is ArgumentException or KeyNotFoundException or InvalidDataException or System.Text.Json.JsonException or
            IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            Log.Warning("客户端网关查询失败：{Version}，{Reason}", version, exception.Message);
            return Base64(new GateServer { Retcode = 1, Msg = exception.Message });
        }
    }
}
