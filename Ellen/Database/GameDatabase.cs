using Ellen.Configuration;
using Ellen.Game;
using Serilog;

namespace Ellen.Database;

public sealed partial class GameDatabase : IDisposable
{
    private static GameDatabase? _instance;
    public static GameDatabase Instance => _instance ?? throw new InvalidOperationException("数据库尚未初始化。");
    private readonly object _writeLock = new();
    private readonly Dictionary<uint, Player> _players = [];
    private readonly string _root;
    private readonly FileStream _lease;
    private AccountLedger _ledger;
    private string AccountPath => Path.Combine(_root, "accounts.save");
    private string PlayerPath(uint uid) => Path.Combine(_root, "players", uid + ".save");
    private GameDatabase(string root)
    {
        _root = root; Directory.CreateDirectory(root);
        _lease = new(Path.Combine(root, "database.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        try { _ledger = File.Exists(AccountPath) ? SaveFile.Read<AccountLedger>(AccountPath) : new(); }
        catch { _lease.Dispose(); throw; }
    }
    public static void Initialize(DatabaseOptions options)
    {
        if (_instance is not null) throw new InvalidOperationException("数据库不可重复初始化。");
        _instance = new(options.Path); Log.Information("文件数据库已初始化：{Path}", options.Path);
    }
    public Player GetOrCreateByAccount(int channelId, string openId)
    {
        lock (_writeLock)
        {
            if (!uint.TryParse(openId, out uint aid) || !_ledger.Accounts.ContainsKey(aid)) throw new AccountIdentityException(-201, "账号不存在。");
            string key = $"{channelId}:{aid}";
            if (!_ledger.Players.TryGetValue(key, out uint uid))
            {
                if (_ledger.NextPlayerId == uint.MaxValue) throw new InvalidOperationException("玩家 ID 已用尽。");
                uid = _ledger.NextPlayerId++; _ledger.Players.Add(key, uid);
                try { SaveFile.Write(AccountPath, _ledger); }
                catch { _ledger.Players.Remove(key); throw; }
            }
            if (_players.TryGetValue(uid, out var cached)) return cached;
            bool isNew = !File.Exists(PlayerPath(uid));
            PlayerSaveData data = isNew ? new() { Uid = uid, AccountId = aid.ToString(), ChannelId = channelId, CreatedAt = Now } : SaveFile.Read<PlayerSaveData>(PlayerPath(uid));
            if (data.Version != 1 || data.Uid != uid || data.AccountId != aid.ToString() || data.ChannelId != channelId) throw new InvalidDataException("玩家存档身份或版本不匹配。");
            Player player = new(data, isNew);
            if (isNew) { SaveFile.Write(PlayerPath(uid), data); player.ClearDirty(); }
            _players.Add(uid, player); return player;
        }
    }
    public Player[] GetLoadedPlayers() { lock (_writeLock) return _players.Values.ToArray(); }
    public void Save(Player player)
    {
        if (!Monitor.IsEntered(player.SyncRoot)) throw new InvalidOperationException("保存必须持有玩家锁。");
        SaveFile.Write(PlayerPath(player.Uid), player.SaveData);
    }
    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    public void Dispose() { _lease.Dispose(); if (ReferenceEquals(_instance, this)) _instance = null; }
}
