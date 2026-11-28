using Ellen.Database;
using Ellen.Gateway;
using ProtoBuf;

namespace Ellen.Game;

public sealed class Player
{
    private readonly List<PlayerLogicBase> _logics = [];
    public uint Uid { get; }
    public uint AccountId { get; }
    public int ChannelId { get; }
    public object SyncRoot { get; } = new();
    public PlayerSaveData SaveData { get; }
    public GatewaySession? Session { get; internal set; }
    public bool IsDirty { get; private set; }
    public PlayerBasicLogic Basic { get; }
    public CustomizationLogic Customization { get; }
    public RosterLogic Roster { get; }
    public ChsTeamLogic ChsTeams { get; }
    public AdventureSceneLogic AdventureScene { get; }
    public AdventureProgressLogic AdventureProgress { get; }

    private Player(uint uid, uint accountId, int channelId, PlayerSaveData saveData)
    {
        Uid = uid;
        AccountId = accountId;
        ChannelId = channelId;
        SaveData = saveData;
        Basic = Add(new PlayerBasicLogic(this));
        Customization = Add(new CustomizationLogic(this));
        Roster = Add(new RosterLogic(this));
        ChsTeams = Add(new ChsTeamLogic(this));
        AdventureScene = Add(new AdventureSceneLogic(this));
        AdventureProgress = Add(new AdventureProgressLogic(this));
    }

    internal static Player CreateNew(uint uid, uint accountId, int channelId)
    {
        Player player = new(uid, accountId, channelId, InitialPlayerTemplate.Create());
        lock (player.SyncRoot)
        {
            player.MarkDirty();
            foreach (var logic in player._logics) logic.OnCreate();
        }
        return player;
    }

    internal static Player FromBlob(uint uid, uint accountId, int channelId, byte[] blob)
    {
        if (blob.Length == 0) throw new InvalidDataException($"玩家 {uid} 的存档为空。");
        using MemoryStream stream = new(blob, writable: false);
        Player player = new(uid, accountId, channelId, Serializer.Deserialize<PlayerSaveData>(stream));
        lock (player.SyncRoot)
        {
            player.IsDirty = InitialPlayerTemplate.EnsureComps(player.SaveData);
            foreach (var logic in player._logics) logic.OnLoad();
        }
        return player;
    }

    public void OnLogin()
    {
        RequireLock();
        foreach (var logic in _logics) logic.OnLogin();
        Trigger(PlayerEventType.Login);
    }
    public void MarkDirty() { RequireLock(); IsDirty = true; }
    internal void MarkSaved() { RequireLock(); IsDirty = false; }

    public void Save() => GameDatabase.Instance.Save(this);

    internal void BeforeSave()
    {
        RequireLock();
        foreach (var logic in _logics) logic.BeforeSave();
    }

    internal byte[] SaveToBlob()
    {
        RequireLock();
        using MemoryStream stream = new();
        Serializer.Serialize(stream, SaveData);
        return stream.ToArray();
    }

    public void Trigger(PlayerEventType type, int param1 = 0, int param2 = 0, int param3 = 0, object? state = null)
    {
        RequireLock();
        foreach (var logic in _logics) logic.OnPlayerEvent(type, param1, param2, param3, state);
    }

    private T Add<T>(T logic) where T : PlayerLogicBase
    {
        _logics.Add(logic);
        return logic;
    }

    public void RequireLock() { if (!Monitor.IsEntered(SyncRoot)) throw new InvalidOperationException("玩家操作必须持有 SyncRoot。"); }
}
