namespace Ellen.Database;

public sealed class AccountEntity
{
    public uint Aid { get; set; }
    public string Username { get; set; } = "";
    public string NormalizedUsername { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string AreaCode { get; set; } = "";
    public string Password { get; set; } = "";
    public string SessionToken { get; set; } = "";
    public long SessionExpires { get; set; }
    public string GameToken { get; set; } = "";
    public long GameExpires { get; set; }
    public string ComboToken { get; set; } = "";
    public long ComboExpires { get; set; }
    public int ComboChannelId { get; set; }
    public long CreatedAt { get; set; }
    public long UpdatedAt { get; set; }
}

public sealed class PlayerEntity
{
    public uint Uid { get; set; }
    public uint AccountId { get; set; }
    public int ChannelId { get; set; }
    public byte[] Data { get; set; } = [];
}
