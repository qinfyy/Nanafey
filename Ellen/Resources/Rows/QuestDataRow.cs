// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class QuestDataRow : ExcelRowBase
{
    [HsrField(Order = 6)] public uint[] UnlockParamList = [];
    [HsrField(Order = 4)] public string ImagePath = "";
    [HsrField(Order = 5)] public QuestUnlockType UnlockType;
    [HsrField(Order = 9)] public uint GotoID;
    [HsrField(Order = 2)] public HsrTextId QuestTitle;
    [HsrField(Order = 3)] public HsrTextId QuestDisplay;
    [HsrField(Order = 8)] public uint FinishWayID;
    [HsrField(Order = 1)] public uint QuestType;
    [HsrField(Order = 0)] public uint QuestID;
    [HsrField(Order = 7)] public uint RewardID;
    public override uint GetId() => unchecked((uint)(QuestID));
}
