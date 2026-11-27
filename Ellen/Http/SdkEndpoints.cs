using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ellen.Configuration;
using Ellen.Database;
using Microsoft.AspNetCore.Mvc;

namespace Ellen.Http;

public static class SdkEndpoints
{
    internal static IReadOnlyList<string> Products { get; } = ["abc_cn", "abc_global", "abc"];
    private const string GameName = "NexusAnima";
    private static readonly string[] Methods = ["GET", "POST"];
    private static IResult Success(object? data) => Results.Json(new { retcode = 0, message = "OK", data });
    private static IResult Error(int retcode, string message) => Results.Json(new { retcode, message, data = (object?)null });
    public static void MapSdkEndpoints(this WebApplication app)
    {
        app.MapGet("/_ts", () => Success(new { ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() }));
        foreach (string game in Products)
        {
            string gameKey = game;
            var group = app.MapGroup("/" + game);
            group.MapMethods("/mdk/shield/api/loadConfig", Methods, () => Success(new
            {
                id = 24, game_key = gameKey, client = "PC", identity = "I_IDENTITY", guest = false, ignore_versions = "", scene = "S_NORMAL",
                name = GameName, disable_regist = !Config.Account.AutoCreate, enable_email_captcha = false, thirdparty = Array.Empty<string>(),
                disable_mmt = true, server_guest = false, thirdparty_ignore = new { }, thirdparty_login_configs = new { }, enable_ps_bind_account = false,
                enable_age_gate = false, initialize_firebase = false, bbs_auth_login = false, bbs_auth_login_ignore = Array.Empty<string>(),
                fetch_instance_id = false, enable_flash_login = false
            }));
            group.MapPost("/mdk/shield/api/login", ShieldLogin);
            group.MapPost("/mdk/shield/api/verify", ShieldVerify);
            group.MapMethods("/account/ma-passport/api/getConfig", Methods, () => Success(new { age_gate_enabled = false }));
            group.MapMethods("/combo/granter/api/getConfig", Methods, () => Success(new
            {
                protocol = true, qr_enabled = false, log_level = "INFO", announce_url = Config.Server.PublicHttpUrl + "/abc/announcement/index.html",
                push_alias_type = 0, disable_ysdk_guard = true, enable_announce_pic_popup = false, app_name = GameName,
                qr_enabled_apps = new { bbs = false, cloud = false }, qr_app_icons = new { app = "", bbs = "", cloud = "" }, qr_cloud_display_name = "",
                enable_user_center = true, functional_switch_configs = new { }, ugc_protocol = false
            }));
            group.MapMethods("/combo/granter/api/compareProtocolVersion", Methods, () => Success(new { modified = false, protocol = (object?)null }));
            group.MapMethods("/mdk/agreement/api/getAgreementInfos", Methods, () => Success(new { marketing_agreements = Array.Empty<object>() }));
            group.MapMethods("/combo/granter/api/getFont", Methods, () => Success(new { fonts = Array.Empty<object>() }));
            group.MapMethods("/combo/red_dot/list", Methods, () => Success(new { infos = Array.Empty<object>() }));
            group.MapGet("/combo/sdkconfig/oaid/api/getConfig", () => Error(-4002, "not found"));
            app.MapGet($"/common/{game}/announcement/api/getAnnList", Announcements);
            app.MapGet($"/common/{game}/announcement/api/getAnnContent", () => Success(new { list = Array.Empty<object>() }));
            app.MapGet($"/common/{game}/announcement/api/getAlertAnn", () => Success(new { alert = false, alert_id = 0, remind = false, extra_remind = false }));
            app.MapGet($"/common/{game}/announcement/api/getAlertPic", () => Success(new { total = 0, list = Array.Empty<object>() }));
        }
        app.MapPost("/account/risky/api/check", () => Success(new { id = "none", action = "ACTION_NONE", geetest = (object?)null }));
        app.MapGet("/combo/box/api/config/sdk/combo", () => Success(new
        {
            vals = new
            {
                kibana_pc_config = JsonSerializer.Serialize(new { enable = 0, level = "Info", modules = new[] { "download" } }),
                network_report_config = JsonSerializer.Serialize(new { enable = 0, status_codes = new[] { 206 }, url_paths = new[] { "dataUpload", "red_dot" } }),
                telemetry_config = JsonSerializer.Serialize(new { dataupload_enable = 0 }), list_price_tierv2_enable = "false", enable_web_dpi = "true",
                enable_attribution = "false", enable_oaid = "false", hotfix_config = "false", login_flow_notification = "{\"enable\":0}"
            }
        }));
        foreach (string location in new[] { "porte-cn", "porte-os" })
            app.MapGet($"/combo/box/api/config/{location}/porte", () => Success(new
            { vals = new { cryptoConfig = JsonSerializer.Serialize(new { downgrade = true, disabledVersionsBelow = 9, disabledDeviceModels = Array.Empty<string>() }) } }));
        app.MapGet("/combo/box/api/config/sw/precache", () => Success(new { vals = new { url = "", enable = "false" } }));
        app.MapMethods("/device-fp/api/getFp", Methods, FingerprintAsync);
        app.MapMethods("/device-fp/api/getExtList", Methods, () => Success(new { code = 200, msg = "ok", ext_list = Array.Empty<string>(), pkg_list = Array.Empty<string>(), pkg_str = "" }));
        app.MapPost("/data_abtest_api/config/experiment/list", () => Results.Json(new { retcode = 0, success = true, message = "", data = Array.Empty<object>() }));
        app.MapGet("/abc/announcement/index.html", () => Results.Content("<!doctype html><html lang=\"zh-cn\"><meta charset=\"utf-8\"><title>Nanafey</title></html>", "text/html"));
        app.MapGet("/abc/agreement", () => Results.Content("<!doctype html><html lang=\"zh-cn\"><meta charset=\"utf-8\"><title>Nanafey</title><body>本服务为本地研究服务器。</body></html>", "text/html"));
        app.MapGet("/abc/privacy", () => Results.Content("<!doctype html><html lang=\"zh-cn\"><meta charset=\"utf-8\"><title>Nanafey</title><body>账号与玩家存档保存在服务器本地。</body></html>", "text/html"));
        app.MapMethods("/ptolemaios_api/api/getPatch", Methods, () => Success(new
        {
            patch_strategy_id = 0, patch_id = 0, patch_version = "", md5 = "", file_url = "", file_name = "", patch_action = 0, update_type = 0,
            dialog_num = 0, dialog_period_type = 0, dialog_period = 0, dialog_title = "", dialog_content = "", im_page_ids = Array.Empty<int>()
        }));
        app.MapPost("/sdk_global/marker/api/genMark", () => Error(-4002, "本服已关闭水印"));
        foreach (string path in new[] { "/sdk/dataUpload", "/adsdk/dataUpload", "/apm/dataUpload", "/crashdump/dataUpload", "/crashlog", "/uilog" })
            app.MapPost(path, () => Results.Json(new { code = 0 }));
        app.MapPost("/common/h5log/log/batch", () => Success(null));
        app.MapGet("/sdk_global/apphub/api/getAttributionReportConfig", () => Success(new { enabled = false }));
    }
    private static IResult ShieldLogin([FromBody] ShieldLoginRequest? request)
    {
        if (request is null) return Error(-202, "登录请求格式错误");
        try
        {
            string password = request.IsCrypto ? SdkCredentials.Decrypt(request.Password) : request.Password;
            var result = GameDatabase.Instance.LoginAccountByPassword(request.Account, password, Config.Account.AutoCreate, Config.Account.VerifyPassword);
            return ShieldAccount(result.Account, result.Token);
        }
        catch (AccountIdentityException exception) { return Error(exception.Retcode, exception.Message); }
    }
    private static IResult ShieldVerify([FromBody] ShieldVerifyRequest? request)
    {
        if (request is null) return Error(-202, "验证请求格式错误");
        try { var result = GameDatabase.Instance.VerifyAccountSession(request.Uid, 1, request.Token, false); return ShieldAccount(result.Account, request.Token); }
        catch (AccountIdentityException exception) { return Error(exception.Retcode, exception.Message); }
    }
    private static IResult ShieldAccount(AccountProfile profile, string token) => Success(new
    {
        account = new
        {
            uid = profile.Aid, name = profile.AccountName, email = profile.Email, mobile = profile.Mobile, is_email_verify = profile.Email.Length == 0 ? "0" : "1",
            realname = "***", identity_card = "******************", token, safe_mobile = "", facebook_name = "", twitter_name = "", game_center_name = "", google_name = "",
            apple_name = "", sony_name = "", tap_name = "", country = "", reactivate_ticket = "", area_code = profile.AreaCode, device_grant_ticket = ""
        },
        device_grant_required = false, realname_operation = "NONE", realperson_required = false, safe_mobile_required = false
    });
    private static IResult Announcements() => Success(new
    {
        list = Array.Empty<object>(), total = 0, type_list = Array.Empty<object>(), alert = false, alert_id = 0, timezone = 8,
        pic_list = Array.Empty<object>(), pic_total = 0, pic_type_list = Array.Empty<object>(), pic_alert = false, pic_alert_id = 0
    });
    private static async Task<IResult> FingerprintAsync(HttpRequest request)
    {
        string id = request.Query["device_id"].ToString(), supplied = request.Query["device_fp"].ToString();
        try
        {
            if (request.Method == "POST")
            {
                using var body = await JsonDocument.ParseAsync(request.Body, cancellationToken: request.HttpContext.RequestAborted);
                if (body.RootElement.ValueKind != JsonValueKind.Object) return Error(-202, "无效设备请求");
                if (body.RootElement.TryGetProperty("device_id", out var value) && value.ValueKind == JsonValueKind.String) id = value.GetString() ?? "";
                if (body.RootElement.TryGetProperty("device_fp", out value) && value.ValueKind == JsonValueKind.String) supplied = value.GetString() ?? "";
            }
            if (id.Length > 512 || supplied.Length > 128) return Error(-202, "设备字段过长");
            string fingerprint = supplied.Length > 0 ? supplied : Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(id.Length == 0 ? "nanafey" : id)))[..13];
            return Success(new { device_fp = fingerprint, code = 200, msg = "ok" });
        }
        catch (JsonException) { return Error(-202, "无效设备请求"); }
    }
    private sealed class ShieldLoginRequest
    {
        [JsonPropertyName("account")] public string Account { get; init; } = "";
        [JsonPropertyName("password")] public string Password { get; init; } = "";
        [JsonPropertyName("is_crypto")] public bool IsCrypto { get; init; }
    }
    private sealed class ShieldVerifyRequest
    {
        [JsonPropertyName("uid")] public string Uid { get; init; } = "";
        [JsonPropertyName("token")] public string Token { get; init; } = "";
    }
}
