using System.Security.Cryptography;
using System.Text;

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
        account = Required(account, 512); password ??= "";
        if (password.Length > 1024) throw new AccountIdentityException(-202, "密码过长。");
        if (verifyPassword && password.Length == 0) throw new AccountIdentityException(-202, "已启用密码校验，密码不能为空。");
        lock (_writeLock)
        {
            var entity = _ledger.Accounts.Values.SingleOrDefault(value => string.Equals(value.Username, account, StringComparison.OrdinalIgnoreCase) || value.Mobile == account);
            bool created = entity is null;
            if (entity is null)
            {
                if (!autoCreate) throw new AccountIdentityException(-201, "账号不存在。");
                entity = CreateAccount(account, "", "");
                if (verifyPassword)
                {
                    entity.PasswordSalt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
                    entity.PasswordHash = HashPassword(password, entity.PasswordSalt);
                }
            }
            else if (verifyPassword && (entity.PasswordHash.Length == 0 || !TokenMatches(entity.PasswordHash, HashPassword(password, entity.PasswordSalt))))
                throw new AccountIdentityException(-201, "账号或密码错误。");
            entity.SessionToken = GenerateToken(); entity.SessionExpires = Now + (long)TimeSpan.FromDays(30).TotalMilliseconds; entity.UpdatedAt = Now;
            SaveAccounts(); return new(ToProfile(entity), 1, entity.SessionToken, created);
        }
    }
    public AccountTokenResult LoginAccountByMobileCaptcha(string mobile, string areaCode, string captcha, bool autoCreate = true)
    {
        mobile = Required(mobile, 512); areaCode = Required(areaCode, 512); _ = Required(captcha, 32);
        lock (_writeLock)
        {
            var entity = _ledger.Accounts.Values.SingleOrDefault(value => value.Mobile == mobile);
            bool created = entity is null;
            if (entity is null)
            {
                if (!autoCreate) throw new AccountIdentityException(-201, "账号不存在。");
                entity = CreateAccount("", mobile, areaCode);
            }
            entity.AreaCode = areaCode; entity.SessionToken = GenerateToken(); entity.SessionExpires = Now + (long)TimeSpan.FromDays(30).TotalMilliseconds;
            entity.UpdatedAt = Now; SaveAccounts(); return new(ToProfile(entity), 1, entity.SessionToken, created);
        }
    }
    public AccountVerifyResult VerifyAccountSession(string mid, int tokenType, string token, bool refresh)
    {
        lock (_writeLock)
        {
            var entity = FindAccount(mid); ValidateToken(entity, tokenType, token);
            AccountTokenResult? replacement = null;
            if (refresh && entity.SessionExpires - Now < TimeSpan.FromDays(7).TotalMilliseconds)
            {
                entity.SessionToken = GenerateToken(); entity.SessionExpires = Now + (long)TimeSpan.FromDays(30).TotalMilliseconds;
                replacement = new(ToProfile(entity), 1, entity.SessionToken, false); SaveAccounts();
            }
            return new(ToProfile(entity), replacement);
        }
    }
    public AccountTokenResult ExchangeAccountToken(string mid, int sourceTokenType, string sourceToken, int destinationTokenType)
    {
        if (destinationTokenType != 4) throw new AccountIdentityException(-202, "不支持的令牌类型。");
        lock (_writeLock)
        {
            var entity = FindAccount(mid); ValidateToken(entity, sourceTokenType, sourceToken);
            entity.GameToken = GenerateToken(); entity.GameExpires = Now + (long)TimeSpan.FromDays(2).TotalMilliseconds;
            SaveAccounts(); return new(ToProfile(entity), 4, entity.GameToken, false);
        }
    }
    public AccountComboResult GrantAccountComboToken(string aid, string gameToken, int channelId)
    {
        if (channelId < 1) throw new AccountIdentityException(-202, "渠道无效。");
        lock (_writeLock)
        {
            var entity = FindAccount(aid);
            bool valid = entity.SessionExpires > Now && TokenMatches(entity.SessionToken, gameToken) || entity.GameExpires > Now && TokenMatches(entity.GameToken, gameToken);
            if (!valid) throw new AccountIdentityException(-201, "登录令牌无效或过期。");
            entity.ComboToken = GenerateToken(); entity.ComboExpires = Now + (long)TimeSpan.FromDays(2).TotalMilliseconds; entity.ComboChannelId = channelId;
            SaveAccounts(); return new(ToProfile(entity), entity.ComboToken);
        }
    }
    public bool ValidateAccountComboToken(int channelId, string aid, string comboToken)
    {
        lock (_writeLock)
        {
            return uint.TryParse(aid, out uint id) && _ledger.Accounts.TryGetValue(id, out var account) && channelId > 0 &&
                account.ComboChannelId == channelId && account.ComboExpires > Now && TokenMatches(account.ComboToken, comboToken);
        }
    }
    private void SaveAccounts()
    {
        try { SaveFile.Write(AccountPath, _ledger); }
        catch { _ledger = File.Exists(AccountPath) ? SaveFile.Read<AccountLedger>(AccountPath) : new(); throw; }
    }
    private AccountEntity CreateAccount(string name, string mobile, string area)
    {
        if (_ledger.NextAccountId == uint.MaxValue) throw new AccountIdentityException(-201, "账号 ID 已用尽。");
        var account = new AccountEntity { Aid = _ledger.NextAccountId++, Username = name, Mobile = mobile, AreaCode = area, CreatedAt = Now, UpdatedAt = Now };
        _ledger.Accounts.Add(account.Aid, account); return account;
    }
    private AccountEntity FindAccount(string aid) => uint.TryParse(aid, out uint id) && _ledger.Accounts.TryGetValue(id, out var entity) ? entity :
        throw new AccountIdentityException(-201, "账号不存在。");
    private static void ValidateToken(AccountEntity entity, int kind, string token)
    {
        bool valid = kind switch { 1 => entity.SessionExpires > Now && TokenMatches(entity.SessionToken, token), 4 => entity.GameExpires > Now && TokenMatches(entity.GameToken, token), _ => false };
        if (!valid) throw new AccountIdentityException(-201, "登录令牌无效或过期。");
    }
    private static string Required(string? value, int length)
    {
        value = value?.Trim();
        return string.IsNullOrEmpty(value) || value.Length > length ? throw new AccountIdentityException(-202, "请求字段无效。") : value;
    }
    private static string GenerateToken() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
    private static string HashPassword(string password, string salt) => Convert.ToHexString(Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromHexString(salt), 100000, HashAlgorithmName.SHA256, 32));
    private static bool TokenMatches(string expected, string? value) => expected.Length > 0 && value is not null &&
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(value));
    private static AccountProfile ToProfile(AccountEntity entity) => new(entity.Aid.ToString(), entity.Username.Contains('@') ? "" : entity.Username,
        entity.Username.Contains('@') ? entity.Username : "", entity.AreaCode, entity.Mobile);
}
