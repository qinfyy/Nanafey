// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StoryLineFloorDataRow : ExcelRowBase
{
    [HsrField(Order = 2)] public string ConditionExpression = "";
    [HsrField(Order = 0)] public uint FloorID;
    [HsrField(Order = 1)] public uint StoryLineID;
    [HsrField(Order = 3)] public uint DimensionID;
    public override uint GetId() => unchecked((uint)(FloorID));
}
