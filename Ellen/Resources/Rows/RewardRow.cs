// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RewardRow : ExcelRowBase
{
    [HsrField(Order = 11)] public uint ItemID_3;
    [HsrField(Order = 26)] public uint Rank_6;
    [HsrField(Order = 2)] public uint Hcoin;
    [HsrField(Order = 20)] public uint Count_5;
    [HsrField(Order = 21)] public uint Level_5;
    [HsrField(Order = 9)] public uint Level_2;
    [HsrField(Order = 22)] public uint Rank_5;
    [HsrField(Order = 25)] public uint Level_6;
    [HsrField(Order = 16)] public uint Count_4;
    [HsrField(Order = 12)] public uint Count_3;
    [HsrField(Order = 19)] public uint ItemID_5;
    [HsrField(Order = 7)] public uint ItemID_2;
    [HsrField(Order = 24)] public uint Count_6;
    [HsrField(Order = 0)] public uint RewardID;
    [HsrField(Order = 8)] public uint Count_2;
    [HsrField(Order = 13)] public uint Level_3;
    [HsrField(Order = 3)] public uint ItemID_1;
    [HsrField(Order = 10)] public uint Rank_2;
    [HsrField(Order = 1)] public bool IsSpecial;
    [HsrField(Order = 6)] public uint Rank_1;
    [HsrField(Order = 15)] public uint ItemID_4;
    [HsrField(Order = 17)] public uint Level_4;
    [HsrField(Order = 23)] public uint ItemID_6;
    [HsrField(Order = 4)] public uint Count_1;
    [HsrField(Order = 18)] public uint Rank_4;
    [HsrField(Order = 14)] public uint Rank_3;
    [HsrField(Order = 5)] public uint Level_1;
    public override uint GetId() => unchecked((uint)(RewardID));
}
