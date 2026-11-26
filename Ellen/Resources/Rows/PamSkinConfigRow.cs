// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PamSkinConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public string ConfigEntityPath = "";
    [HsrField(Order = 4)] public string ManikinPrefab = "";
    [HsrField(Order = 1)] public string SkinIcon = "";
    [HsrField(Order = 3)] public string JsonPath = "";
    [HsrField(Order = 0)] public uint SkinID;
    public override uint GetId() => unchecked((uint)(SkinID));
}
