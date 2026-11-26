// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarRelicRecommendRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint[] Set4IDList = [];
    [HsrField(Order = 4)] public AvatarPropertyType[] PropertyList4 = [];
    [HsrField(Order = 3)] public AvatarPropertyType[] PropertyList3 = [];
    [HsrField(Order = 7)] public RelicRecommendProperty[] PropertyList = [];
    [HsrField(Order = 8)] public AvatarPropertyType[] SubAffixPropertyList = [];
    [HsrField(Order = 6)] public AvatarPropertyType[] PropertyList6 = [];
    [HsrField(Order = 5)] public AvatarPropertyType[] PropertyList5 = [];
    [HsrField(Order = 9)] public uint[] ScoreRankList = [];
    [HsrField(Order = 2)] public uint[] Set2IDList = [];
    [HsrField(Order = 10)] public HsrFixPoint LocalCriticalChance;
    [HsrField(Order = 0)] public uint AvatarID;
    public override uint GetId() => unchecked((uint)((int)AvatarID));
}
