using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Ellen.Database;

public sealed record AccountProfile(string Aid, string AccountName, string Email, string AreaCode, string Mobile);
public sealed record AccountTokenResult(AccountProfile Account, int TokenType, string Token, bool IsNewAccount);
public sealed record AccountVerifyResult(AccountProfile Account, AccountTokenResult? NewToken);
public sealed record AccountComboResult(AccountProfile Account, string ComboToken);
public sealed class AccountIdentityException(int retcode, string message) : Exception(message) { public int Retcode { get; } = retcode; }

public sealed partial class GameDatabase
{
    public AccountTokenResult LoginAccountByPassword(string account, string password, bool autoCreate = true, bool verifyPassword = true)
    {
        account = Required(account, 512);
        password ??= "";
        if (password.Length > 1024) throw new AccountIdentityException(-202, "密码过长。");
        if (verifyPassword && password.Length == 0) throw new AccountIdentityException(-202, "已启用密码校验，密码不能为空。");
        string normalized = account.ToUpperInvariant();
        lock (_writeLock)
        {
            using var db = CreateContext();
            var entity = db.Accounts.SingleOrDefault(value => value.NormalizedUsername == normalized || value.Mobile == account);
            bool created = entity is null;
            if (entity is null)
            {
                if (!autoCreate) throw new AccountIdentityException(-201, "账号不存在。");
                entity = new AccountEntity { Username = account, NormalizedUsername = normalized, Password = verifyPassword ? password : "", CreatedAt = Now };
                db.Accounts.Add(entity);
            }
            else if (verifyPassword && !string.Equals(entity.Password, password, StringComparison.Ordinal))
                throw new AccountIdentityException(-201, "账号或密码错误。");
            entity.SessionToken = GenerateToken();
            entity.SessionExpires = Now + (long)TimeSpan.FromDays(30).TotalMilliseconds;
            entity.UpdatedAt = Now;
            db.SaveChanges();
            return new(ToProfile(entity), 1, entity.SessionToken, created);
        }
    }

    public AccountVerifyResult VerifyAccountSession(string mid, int tokenType, string token, bool refresh)
    {
        lock (_writeLock)
        {
            using var db = CreateContext();
            var entity = FindAccount(db, mid);
            ValidateToken(entity, tokenType, token);
            AccountTokenResult? replacement = null;
            if (tokenType == 1 && refresh && entity.SessionExpires - Now < TimeSpan.FromDays(7).TotalMilliseconds)
            {
                entity.SessionToken = GenerateToken();
                entity.SessionExpires = Now + (long)TimeSpan.FromDays(30).TotalMilliseconds;
                entity.UpdatedAt = Now;
                db.SaveChanges();
                replacement = new(ToProfile(entity), 1, entity.SessionToken, false);
            }
            return new(ToProfile(entity), replacement);
        }
    }

    public AccountTokenResult ExchangeAccountToken(string mid, int sourceTokenType, string sourceToken, int destinationTokenType)
    {
        if (destinationTokenType != 4) throw new AccountIdentityException(-202, "不支持的令牌类型。");
        lock (_writeLock)
        {
            using var db = CreateContext();
            var entity = FindAccount(db, mid);
            ValidateToken(entity, sourceTokenType, sourceToken);
            entity.GameToken = GenerateToken();
            entity.GameExpires = Now + (long)TimeSpan.FromDays(2).TotalMilliseconds;
            entity.UpdatedAt = Now;
            db.SaveChanges();
            return new(ToProfile(entity), 4, entity.GameToken, false);
        }
    }

    public AccountComboResult GrantAccountComboToken(string aid, string gameToken, int channelId)
    {
        if (channelId < 1) throw new AccountIdentityException(-202, "渠道无效。");
        lock (_writeLock)
        {
            using var db = CreateContext();
            var entity = FindAccount(db, aid);
            bool valid = entity.SessionExpires > Now && TokenMatches(entity.SessionToken, gameToken)
                || entity.GameExpires > Now && TokenMatches(entity.GameToken, gameToken);
            if (!valid) throw new AccountIdentityException(-201, "登录令牌无效或过期。");
            entity.ComboToken = GenerateToken();
            entity.ComboExpires = Now + (long)TimeSpan.FromDays(2).TotalMilliseconds;
            entity.ComboChannelId = channelId;
            entity.UpdatedAt = Now;
            db.SaveChanges();
            return new(ToProfile(entity), entity.ComboToken);
        }
    }

    public bool ValidateAccountComboToken(int channelId, string aid, string comboToken)
    {
        if (channelId < 1 || !uint.TryParse(aid, out uint id)) return false;
        using var db = CreateContext();
        var account = db.Accounts.AsNoTracking().SingleOrDefault(value => value.Aid == id);
        return account is not null && account.ComboChannelId == channelId && account.ComboExpires > Now && TokenMatches(account.ComboToken, comboToken);
    }

    public bool ValidateAccountDeviceTicket(string aid, string comboToken)
    {
        if (!uint.TryParse(aid, out uint id)) return false;
        using var db = CreateContext();
        var account = db.Accounts.AsNoTracking().SingleOrDefault(value => value.Aid == id);
        return account is not null && account.ComboChannelId > 0 && account.ComboExpires > Now && TokenMatches(account.ComboToken, comboToken);
    }

    private static AccountEntity FindAccount(GameDbContext db, string aid) => uint.TryParse(aid, out uint id)
        ? db.Accounts.SingleOrDefault(value => value.Aid == id) ?? throw new AccountIdentityException(-201, "账号不存在。")
        : throw new AccountIdentityException(-201, "账号不存在。");

    private static void ValidateToken(AccountEntity entity, int kind, string token)
    {
        bool valid = kind switch
        {
            1 => entity.SessionExpires > Now && TokenMatches(entity.SessionToken, token),
            4 => entity.GameExpires > Now && TokenMatches(entity.GameToken, token),
            _ => false
        };
        if (!valid) throw new AccountIdentityException(-201, "登录令牌无效或过期。");
    }

    private static string Required(string? value, int length)
    {
        value = value?.Trim();
        return string.IsNullOrEmpty(value) || value.Length > length ? throw new AccountIdentityException(-202, "请求字段无效。") : value;
    }

    private static string GenerateToken() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
    private static bool TokenMatches(string expected, string? value) => expected.Length > 0 && value?.Length == expected.Length
        && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(value));
    private static AccountProfile ToProfile(AccountEntity entity) => new(entity.Aid.ToString(), entity.Username.Contains('@') ? "" : entity.Username,
        entity.Username.Contains('@') ? entity.Username : "", entity.AreaCode, entity.Mobile);
}
