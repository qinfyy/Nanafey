using ProtoBuf;

namespace Ellen.Database;

// 服务器存档独立于客户端网络协议，不向 AbcDumper.Proto 添加业务字段。
[ProtoContract]
public sealed class PlayerSaveData : IExtensible
{
    [ProtoMember(1)] public uint Version { get; set; } = 1;
    [ProtoMember(2)] public uint Uid { get; set; }
    [ProtoMember(3)] public string AccountId { get; set; } = "";
    [ProtoMember(4)] public int ChannelId { get; set; }
    [ProtoMember(5)] public long CreatedAt { get; set; }
    [ProtoMember(6)] public long UpdatedAt { get; set; }
    [ProtoMember(7)] public string Nickname { get; set; } = "";
    [ProtoMember(8)] public AdventurePosition? AdventurePosition { get; set; }
    [ProtoMember(9)] public List<uint> UnlockedTeleports { get; } = [];
    [ProtoMember(10)] public CustomizationSaveData? Customization { get; set; }
    [ProtoMember(11)] public RosterSaveData? Roster { get; set; }
    [ProtoMember(12)] public ChsTeamSaveData? ChsTeams { get; set; }
    private IExtension? _extension;
    IExtension IExtensible.GetExtensionObject(bool createIfMissing) => Extensible.GetExtensionObject(ref _extension, createIfMissing);
}

[ProtoContract]
public sealed class CustomizationSaveData
{
    [ProtoMember(1)] public uint CurrentAvatarId { get; set; }
    [ProtoMember(2)] public List<uint> UnlockedAvatarIds { get; } = [];
}

[ProtoContract]
public sealed class RosterSaveData
{
    [ProtoMember(1)] public List<uint> TrainerIds { get; } = [];
    [ProtoMember(2)] public List<uint> SpriteIds { get; } = [];
}

[ProtoContract]
public sealed class ChsTeamSaveData
{
    [ProtoMember(1)] public uint TeamSpriteCount { get; set; }
    [ProtoMember(2)] public List<ChsTeamEntry> Teams { get; } = [];
}

[ProtoContract]
public sealed class ChsTeamEntry
{
    [ProtoMember(1)] public uint Index { get; set; }
    [ProtoMember(2)] public string Name { get; set; } = "";
}

[ProtoContract]
public sealed class AdventurePosition
{
    [ProtoMember(1)] public float X { get; set; }
    [ProtoMember(2)] public float Y { get; set; }
    [ProtoMember(3)] public float Z { get; set; }
    [ProtoMember(4)] public float RotationX { get; set; }
    [ProtoMember(5)] public float RotationY { get; set; }
    [ProtoMember(6)] public float RotationZ { get; set; }
}
