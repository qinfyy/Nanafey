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
    private IExtension? _extension;
    IExtension IExtensible.GetExtensionObject(bool createIfMissing) => Extensible.GetExtensionObject(ref _extension, createIfMissing);
}
