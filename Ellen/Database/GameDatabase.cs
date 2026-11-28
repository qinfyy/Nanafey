using Ellen.Configuration;
using Ellen.Game;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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
                Player loaded = Player.FromBlob(entity.Uid, entity.AccountId, entity.ChannelId, entity.Data);
                _players.Add(entity.Uid, loaded);
                return loaded;
            }

            using var transaction = db.Database.BeginTransaction();
            entity = new() { AccountId = aid, ChannelId = channelId };
            db.Players.Add(entity);
            db.SaveChanges();
            var player = Player.CreateNew(entity.Uid, entity.AccountId, entity.ChannelId);
            lock (player.SyncRoot)
            {
                player.BeforeSave();
                entity.Data = player.SaveToBlob();
                db.SaveChanges();
                transaction.Commit();
                player.MarkSaved();
            }
            _players.Add(entity.Uid, player);
            return player;
        }
    }

    public Player[] GetLoadedPlayers() { lock (_writeLock) return _players.Values.ToArray(); }

    public void Save(Player player)
    {
        lock (player.SyncRoot)
        {
            if (!player.IsDirty) return;
            player.BeforeSave();
            byte[] data = player.SaveToBlob();
            lock (_writeLock)
            {
                using var db = CreateContext();
                int changed = db.Players.Where(value => value.Uid == player.Uid && value.AccountId == player.AccountId && value.ChannelId == player.ChannelId)
                    .ExecuteUpdate(setters => setters.SetProperty(value => value.Data, data));
                if (changed != 1) throw new InvalidOperationException($"玩家存档不存在或身份不匹配：{player.Uid}");
            }
            player.MarkSaved();
        }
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
