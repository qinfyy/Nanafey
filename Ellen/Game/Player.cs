using Ellen.Database;
using Ellen.Gateway;

namespace Ellen.Game;

public sealed class Player
{
    private readonly PlayerLogicBase[] _logic;
    public uint Uid => SaveData.Uid;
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

    internal Player(PlayerSaveData data, bool isNew)
    {
        SaveData = data;
        Basic = new(this);
        Customization = new(this);
        Roster = new(this);
        ChsTeams = new(this);
        AdventureScene = new(this);
        AdventureProgress = new(this);
        _logic = [Basic, Customization, Roster, ChsTeams, AdventureScene, AdventureProgress];
        lock (SyncRoot)
        {
            if (isNew) foreach (var logic in _logic) logic.OnCreate();
            foreach (var logic in _logic) logic.OnLoad();
        }
    }

    public void OnLogin()
    {
        RequireLock();
        foreach (var logic in _logic) logic.OnLogin();
        Trigger(PlayerEventType.Login);
    }
    public void MarkDirty() { RequireLock(); IsDirty = true; }
    internal void ClearDirty() => IsDirty = false;

    public void Save()
    {
        RequireLock();
        if (!IsDirty) return;
        foreach (var logic in _logic) logic.BeforeSave();
        SaveData.UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        GameDatabase.Instance.Save(this);
        IsDirty = false;
    }

    public void Trigger(PlayerEventType type, int param1 = 0, int param2 = 0, int param3 = 0, object? state = null)
    {
        RequireLock();
        foreach (var logic in _logic) logic.OnPlayerEventType(type, param1, param2, param3, state);
    }

    public void RequireLock() { if (!Monitor.IsEntered(SyncRoot)) throw new InvalidOperationException("玩家操作必须持有 SyncRoot。"); }
}
