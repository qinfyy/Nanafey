// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MonsterDropRow : ExcelRowBase
{
    [HsrField(Order = 3)] public ItemConfig[] DisplayItemList = [];
    [HsrField(Order = 0)] public uint MonsterTemplateID;
    [HsrField(Order = 1)] public uint WorldLevel;
    [HsrField(Order = 2)] public uint AvatarExpReward;
    public override uint GetId() => unchecked((uint)(MonsterTemplateID * 10 + WorldLevel));
}
