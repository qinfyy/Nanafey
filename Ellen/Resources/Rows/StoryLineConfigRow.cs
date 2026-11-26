// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StoryLineConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public ConditionParam BeginCondition = new();
    [HsrField(Order = 7)] public string PerformanceStoryAvatar = "";
    [HsrField(Order = 2)] public ConditionParam EndCondition = new();
    [HsrField(Order = 3)] public string ShowCondition = "";
    [HsrField(Order = 6)] public uint InitAnchorID;
    [HsrField(Order = 4)] public uint InitEntranceID;
    [HsrField(Order = 5)] public uint InitGroupID;
    [HsrField(Order = 0)] public uint StoryLineID;
    [HsrField(Order = 8)] public uint EarlyAccessContentID;
    public override uint GetId() => unchecked((uint)(StoryLineID));
}
