using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Database;

public sealed class AccountLedger
{
    [HsrField(Order = 0)] public uint NextAccountId = 1;
    [HsrField(Order = 1)] public uint NextPlayerId = 10001;
    [HsrField(Order = 2)] public Dictionary<uint, AccountEntity> Accounts = [];
    [HsrField(Order = 3)] public Dictionary<string, uint> Players = [];
}
public sealed class AccountEntity
{
    [HsrField(Order = 0)] public uint Aid;
    [HsrField(Order = 1)] public string Username = "";
    [HsrField(Order = 2)] public string Mobile = "";
    [HsrField(Order = 3)] public string AreaCode = "";
    [HsrField(Order = 4)] public string PasswordHash = "";
    [HsrField(Order = 5)] public string PasswordSalt = "";
    [HsrField(Order = 6)] public string SessionToken = "";
    [HsrField(Order = 7)] public long SessionExpires;
    [HsrField(Order = 8)] public string GameToken = "";
    [HsrField(Order = 9)] public long GameExpires;
    [HsrField(Order = 10)] public string ComboToken = "";
    [HsrField(Order = 11)] public long ComboExpires;
    [HsrField(Order = 12)] public int ComboChannelId;
    [HsrField(Order = 13)] public long CreatedAt;
    [HsrField(Order = 14)] public long UpdatedAt;
}
