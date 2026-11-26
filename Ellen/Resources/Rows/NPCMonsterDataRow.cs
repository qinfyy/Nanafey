// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class NPCMonsterDataRow : ExcelRowBase
{
    [HsrField(Order = 3)] public string JsonPath = "";
    [HsrField(Order = 4)] public string DefaultAIPath = "";
    [HsrField(Order = 2)] public string ConfigEntityPath = "";
    [HsrField(Order = 1)] public HsrTextId NPCName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 9)] public uint MappingInfoID;
    [HsrField(Order = 7)] public bool IsMazeLink;
    [HsrField(Order = 5)] public uint MiniMapIconType;
    [HsrField(Order = 6)] public MonsterRank Rank;
    [HsrField(Order = 8)] public uint PrototypeID;
    public override uint GetId() => unchecked((uint)(ID));
}
