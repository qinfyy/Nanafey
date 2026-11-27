using Ellen.Configuration;
using Ellen.Game;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProtoBuf;
using Serilog;

namespace Ellen.Database;

public sealed partial class GameDatabase : IDisposable
{
    private static GameDatabase? _instance;
    public static GameDatabase Instance => _instance ?? throw new InvalidOperationException("数据库尚未初始化。");
    private readonly object _writeLock = new();
    private readonly Dictionary<uint, Player> _players = [];
    private readonly DbContextOptions<GameDbContext> _options;

    private GameDatabase(DbContextOptions<GameDbContext> options) => _options = options;
    internal GameDbContext CreateContext() => new(_options);

    public static void Initialize(DatabaseOptions options)
    {
        if (_instance is not null) throw new InvalidOperationException("数据库不可重复初始化。");
        if (Directory.Exists(options.Path)) throw new InvalidOperationException("Database:Path 必须指向 SQLite 文件，不能指向旧存档目录。");
        Directory.CreateDirectory(Path.GetDirectoryName(options.Path)!);
        SqliteConnectionStringBuilder connection = new() { DataSource = options.Path, ForeignKeys = true, DefaultTimeout = 5, Pooling = true };
        var context = new DbContextOptionsBuilder<GameDbContext>().UseSqlite(connection.ConnectionString);
        GameDatabase database = new(context.Options);
        using (var db = database.CreateContext())
        {
            db.Database.EnsureCreated();
            db.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
        }
        _instance = database;
        Log.Information("EF Core SQLite 数据库已初始化：{Path}", options.Path);
    }

    public Player GetOrCreateByAccount(int channelId, string openId)
    {
        if (channelId < 1 || !uint.TryParse(openId, out uint aid)) throw new AccountIdentityException(-201, "账号或渠道无效。");
        lock (_writeLock)
        {
            using var db = CreateContext();
            if (!db.Accounts.Any(value => value.Aid == aid)) throw new AccountIdentityException(-201, "账号不存在。");
            var entity = db.Players.AsNoTracking().SingleOrDefault(value => value.AccountId == aid && value.ChannelId == channelId);
            if (entity is not null)
            {
                if (_players.TryGetValue(entity.Uid, out var cached)) return cached;
                using MemoryStream stream = new(entity.Data, writable: false);
                var data = Serializer.Deserialize<PlayerSaveData>(stream);
                ValidateIdentity(data, entity);
                Player loaded = new(data, isNew: false);
                _players.Add(entity.Uid, loaded);
                return loaded;
            }

            using var transaction = db.Database.BeginTransaction();
            entity = new() { AccountId = aid, ChannelId = channelId };
            db.Players.Add(entity);
            db.SaveChanges();
            PlayerSaveData save = new() { Uid = entity.Uid, AccountId = aid.ToString(), ChannelId = channelId, CreatedAt = Now, UpdatedAt = Now };
            Player player = new(save, isNew: true);
            entity.Data = Serialize(save);
            db.SaveChanges();
            transaction.Commit();
            player.ClearDirty();
            _players.Add(entity.Uid, player);
            return player;
        }
    }

    public Player[] GetLoadedPlayers() { lock (_writeLock) return _players.Values.ToArray(); }

    public void Save(Player player)
    {
        player.RequireLock();
        byte[] data = Serialize(player.SaveData);
        lock (_writeLock)
        {
            using var db = CreateContext();
            if (!uint.TryParse(player.SaveData.AccountId, out uint aid)) throw new InvalidDataException("玩家账号无效。");
            int changed = db.Players.Where(value => value.Uid == player.Uid && value.AccountId == aid && value.ChannelId == player.SaveData.ChannelId)
                .ExecuteUpdate(setters => setters.SetProperty(value => value.Data, data));
            if (changed != 1) throw new InvalidOperationException($"玩家存档不存在或身份不匹配：{player.Uid}");
        }
    }

    private static byte[] Serialize(PlayerSaveData data)
    {
        using MemoryStream stream = new();
        Serializer.Serialize(stream, data);
        return stream.ToArray();
    }

    private static void ValidateIdentity(PlayerSaveData data, PlayerEntity entity)
    {
        if (data.Version != 1 || data.Uid != entity.Uid || data.AccountId != entity.AccountId.ToString() || data.ChannelId != entity.ChannelId)
            throw new InvalidDataException("玩家存档身份或版本不匹配。");
    }

    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    public void Dispose()
    {
        lock (_writeLock)
        {
            _players.Clear();
            if (ReferenceEquals(_instance, this)) _instance = null;
        }
    }
}
