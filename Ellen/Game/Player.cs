using Ellen.Database;
using Ellen.Game.Inventory;
using Ellen.Game.Scene;
using Ellen.Game.Mission;
using Ellen.Game.Tutorial;
using Ellen.Gateway;
using Ellen.Proto;
using Google.Protobuf;

namespace Ellen.Game;

public sealed class Player
{
    private readonly PlayerLogicBase[] _logic;
    public uint Uid => SaveData.Uid;
    public object SyncRoot { get; } = new();
    public PlayerSaveData SaveData { get; private set; }
    public GatewaySession? Session { get; internal set; }
    public bool IsDirty { get; private set; }
    public bool NeedsSync { get; private set; }
    public PlayerProfileLogic Profile { get; }
    public InventoryLogic Inventory { get; }
    public CharacterLogic Characters { get; }
    public LineupLogic Lineups { get; }
    public SceneLogic Scene { get; }
    public MissionLogic Missions { get; }
    public TutorialLogic Tutorials { get; }
    public ChatLogic Chat { get; }
    internal Player(PlayerSaveData data, bool isNew)
    {
        SaveData = data; Profile = new(this); Inventory = new(this); Characters = new(this); Lineups = new(this); Scene = new(this); Missions = new(this); Tutorials = new(this);
        Chat = new(this); _logic = [Profile, Inventory, Characters, Lineups, Scene, Missions, Tutorials, Chat];
        lock (SyncRoot)
        {
            if (isNew) foreach (var logic in _logic) logic.OnCreate();
            foreach (var logic in _logic) logic.OnLoad();
            NeedsSync = false;
        }
    }
    public void OnLogin() { foreach (var logic in _logic) logic.OnLogin(); }
    public void MarkDirty(bool sync = true) { RequireLock(); IsDirty = true; NeedsSync |= sync; }
    public void ClearDirty() => IsDirty = false;
    public void Save()
    {
        RequireLock(); if (!IsDirty) return;
        foreach (var logic in _logic) logic.BeforeSave();
        SaveData.UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        GameDatabase.Instance.Save(this); IsDirty = false;
    }
    internal void Restore(PlayerSaveData data) { SaveData = data; IsDirty = NeedsSync = false; }
    public void Send(CmdIds cmdid, IMessage proto) { RequireLock(); Session?.Send(cmdid, proto); }
    public void Sync()
    {
        RequireLock();
        if (NeedsSync)
        {
            PlayerSyncScNotify sync = new() { BasicInfo = Profile.ToProto(), AvatarSync = Characters.ToSync() };
            sync.MaterialList.Add(Inventory.Materials()); sync.EquipmentList.Add(Inventory.Equipment());
            sync.RelicList.Add(Inventory.Relics.ToProto());
            sync.BoardDataSync = Inventory.Unlocks.Board();
            Send(CmdIds.PlayerSyncScNotify, sync); NeedsSync = false;
        }
    }
    public void Trigger(PlayerEventType type, int param1 = 0, int param2 = 0, int param3 = 0, object? state = null)
    {
        RequireLock(); foreach (var logic in _logic) logic.OnPlayerEventType(type, param1, param2, param3, state);
    }
    public void RequireLock() { if (!Monitor.IsEntered(SyncRoot)) throw new InvalidOperationException("玩家操作必须持有 SyncRoot。"); }
}
