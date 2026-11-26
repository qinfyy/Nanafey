// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AchievementDataRow : ExcelRowBase
{
    [HsrField(Order = 8)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 15)] public string PSTrophyID = "";
    [HsrField(Order = 10)] public string Rarity = "";
    [HsrField(Order = 7)] public HsrTextId AchievementDescPS;
    [HsrField(Order = 13)] public uint ShowParamInt1;
    [HsrField(Order = 11)] public uint Advance;
    [HsrField(Order = 1)] public uint SeriesID;
    [HsrField(Order = 3)] public uint LinearQuestID;
    [HsrField(Order = 14)] public RecordType RecordType;
    [HsrField(Order = 9)] public uint Priority;
    [HsrField(Order = 5)] public HsrTextId AchievementDesc;
    [HsrField(Order = 17)] public HsrTextId AchievementTitlePS;
    [HsrField(Order = 16)] public HsrTextId RecordText;
    [HsrField(Order = 0)] public uint AchievementID;
    [HsrField(Order = 12)] public ShowType ShowType;
    [HsrField(Order = 6)] public HsrTextId HideAchievementDesc;
    [HsrField(Order = 4)] public HsrTextId AchievementTitle;
    [HsrField(Order = 2)] public uint QuestID;
    public override uint GetId() => unchecked((uint)(AchievementID));
}
