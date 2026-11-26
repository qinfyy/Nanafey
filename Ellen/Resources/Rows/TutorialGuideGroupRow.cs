// 4.7.51 TutorialGuideGroupRow.FromBinary：VA 0x19FB7F1D0。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TutorialGuideGroupRow : ExcelRowBase
{
    [HsrField(Order = 0)] public uint GroupID;
    [HsrField(Order = 1)] public uint[] TutorialGuideIDList = [];
    [HsrField(Order = 2)] public uint TutorialType;
    [HsrField(Order = 3)] public bool CanReview;
    [HsrField(Order = 4)] public int TutorialShowType;
    [HsrField(Order = 5)] public uint Order;
    [HsrField(Order = 6)] public TutorialTriggerParam[] TriggerParams = [];
    [HsrField(Order = 7)] public TutorialTriggerParam[] FinishTriggerParams = [];
    [HsrField(Order = 8)] public HsrTextId MessageText;
    [HsrField(Order = 9)] public uint RewardID;
    public override uint GetId() => GroupID;
}
