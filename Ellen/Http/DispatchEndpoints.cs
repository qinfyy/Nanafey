using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Ellen.Configuration;

namespace Ellen.Http;

public static class DispatchEndpoints
{
    public static void MapDispatchEndpoints(this WebApplication app)
    {
        ServerOptions server = Config.Server;
        AbcProtoSerializer serializer = new();
        Dispatch dispatch = new() { ErrorCode = Retcode.RetSucc };
        dispatch.RegionList.Add(new Region
        {
            RegionName = server.Region, Title = server.RegionTitle, SdkEnv = server.SdkEnv,
            DispatchUrl = server.PublicHttpUrl + "/query_gateserver"
        });
        Gateserver gateserver = new()
        {
            ErrorCode = Retcode.RetSucc, RegionName = server.Region,
            Ip = server.AdvertiseHost, Port = (uint)server.AdvertisePort, UseTcp = false
        };

        // 配置在启动时固定，预编码响应并在监听前检查协议和密钥。
        string regionList = Convert.ToBase64String(serializer.Serialize(dispatch));
        var envelope = DispatchSecurity.Protect(serializer.Serialize(gateserver));
        app.MapGet("/query_dispatch", () => Results.Text(regionList, "text/plain"));
        app.MapGet("/query_gateserver", () => Results.Json(new { content = envelope.Content, sign = envelope.Sign }));
    }
}
