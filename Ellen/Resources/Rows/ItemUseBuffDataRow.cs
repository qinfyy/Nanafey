// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ItemUseBuffDataRow : ExcelRowBase
{
    [HsrField(Order = 2)] public ItemFoodUseTag[] ConsumeTag = [];
    [HsrField(Order = 5)] public HsrFixPoint[] MazeBuffParam = [];
    [HsrField(Order = 11)] public string UseEffect = "";
    [HsrField(Order = 7)] public HsrFixPoint[] MazeBuffParam2 = [];
    [HsrField(Order = 3)] public ItemFoodTargetType UseTargetType;
    [HsrField(Order = 1)] public uint ConsumeType;
    [HsrField(Order = 8)] public int SatietyValue;
    [HsrField(Order = 18)] public uint ActivityCount;
    [HsrField(Order = 9)] public uint UseMultipleMax;
    [HsrField(Order = 15)] public float PreviewPowerPercent;
    [HsrField(Order = 0)] public uint UseDataID;
    [HsrField(Order = 6)] public uint MazeBuffID2;
    [HsrField(Order = 10)] public bool IsCheckHP;
    [HsrField(Order = 17)] public bool IsShowUseMultipleSlider;
    [HsrField(Order = 16)] public bool IsShowItemDesc;
    [HsrField(Order = 14)] public float PreviewSkillPoint;
    [HsrField(Order = 12)] public float PreviewHPRecoveryPercent;
    [HsrField(Order = 13)] public float PreviewHPRecoveryValue;
    [HsrField(Order = 4)] public uint MazeBuffID;
    public override uint GetId() => unchecked((uint)(UseDataID));
}
