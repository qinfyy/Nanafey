// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightStageRouteConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint SectionID;
    [HsrField(Order = 1)] public uint ChapterID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public uint NodeTemplateID;
    public override uint GetId() => unchecked((uint)((int)ID));
}
