// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PlaneEventRow : ExcelRowBase
{
    [HsrField(Order = 7)] public ItemConfig[] DisplayItemList = [];
    [HsrField(Order = 3)] public uint[] DropList = [];
    [HsrField(Order = 2)] public uint StageID;
    [HsrField(Order = 4)] public uint Reward;
    [HsrField(Order = 0)] public uint EventID;
    [HsrField(Order = 5)] public bool IsUseMonsterDrop;
    [HsrField(Order = 6)] public uint AvatarExpReward;
    [HsrField(Order = 1)] public uint WorldLevel;
    public override uint GetId() => unchecked((uint)(EventID * 10 + WorldLevel));
}
