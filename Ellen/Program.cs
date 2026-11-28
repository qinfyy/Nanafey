using Serilog;
using Ellen.Configuration;
using Ellen.Database;
using Ellen.Gateway;
using Ellen.Http;
using Nanafey.Protocol;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(Path.Combine(Directory.GetCurrentDirectory(), "logs", "nanafey-.log"), rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14)
    .CreateLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
    Config.Initialize(builder.Configuration, builder.Environment.ContentRootPath);
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(Path.Combine(Directory.GetCurrentDirectory(), "logs", "nanafey-.log"), rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14)
        .CreateLogger();
    builder.Host.UseSerilog();
    builder.WebHost.UseUrls($"http://0.0.0.0:{Config.Server.HttpPort}");
    builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 1024 * 1024);
    builder.Services.AddHostedService<GatewayHostedService>();
    builder.Services.AddDispatchServices();
    GameDatabase.Initialize(Config.Database);
    using var database = GameDatabase.Instance;
    WebApplication app = builder.Build();
    app.UseSerilogRequestLogging();
    int protocolCount = Enum.GetValues<CmdId>().Length;
    app.MapGet("/", () => Results.Json(new { status = "ok", server = "Nanafey", game = "NexusAnima", transport = "KCP", protocols = protocolCount }));
    app.MapAccountEndpoints(); app.MapSdkEndpoints(); app.MapDispatchEndpoints(); app.MapGameMasterEndpoints();
    await app.RunAsync();
}
catch (Exception exception)
{
    Log.Fatal(exception, "服务器异常终止");
}
finally
{
    await Log.CloseAndFlushAsync();
}
