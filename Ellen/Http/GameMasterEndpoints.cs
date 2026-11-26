using System.Net;
using System.Security.Cryptography;
using System.Text;
using Ellen.Configuration;
using Ellen.GameMaster;

namespace Ellen.Http;

public static class GameMasterEndpoints
{
    public static IEndpointRouteBuilder MapGameMasterEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/gm", Invoke); return app;
    }
    private static IResult Invoke(HttpContext context)
    {
        context.Response.Headers.CacheControl = "no-store";
        string configured = Config.GameMaster.ApiKey;
        if (configured.Length == 0)
        {
            var address = context.Connection.RemoteIpAddress;
            if (address is null || !IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address))
                return Results.Json(GmCommandResult.Failure("未配置 GM 密钥，仅允许本机访问。"), statusCode: 403);
        }
        else
        {
            var header = context.Request.Headers.Authorization; var query = context.Request.Query["access_token"];
            if (header.Count > 1 || query.Count > 1 || header.Count + query.Count > 1)
                return Results.Json(GmCommandResult.Failure("只能传递一个 Bearer 或 access_token 令牌。"), statusCode: 400);
            string credentials = header.ToString();
            string token = query.Count == 1 ? query.ToString() : credentials.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? credentials[7..].Trim() : "";
            if (token.Length == 0 || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(token), Encoding.UTF8.GetBytes(configured)))
            {
                context.Response.Headers.WWWAuthenticate = "Bearer";
                return Results.Json(GmCommandResult.Failure("GM 密钥无效。"), statusCode: 401);
            }
        }
        var content = context.Request.Query["content"];
        if (content.Count != 1 || string.IsNullOrWhiteSpace(content[0])) return Results.Json(GmCommandResult.Failure("需要唯一的 content 参数。"), statusCode: 400);
        return Results.Json(GameMasterService.Execute(content[0]!));
    }
}
