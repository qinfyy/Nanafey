// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ConstValueCommonRow : ExcelRowBase
{
    [HsrField(Order = 0)] public string ConstValueName = "";
    [HsrField(Order = 1)] public DynamicValue Value = new();
    public override uint GetId() => throw new NotSupportedException("该表尚未恢复 uint ID 查询视图，请使用 Rows。");
}
