// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ContentPackageConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public string ReleaseCondition = "";
    [HsrField(Order = 6)] public string GuideConditions = "";
    [HsrField(Order = 1)] public uint[] MainMissionIDList = [];
    [HsrField(Order = 2)] public string EarlyAccessCondition = "";
    [HsrField(Order = 4)] public uint ActivityModuleID;
    [HsrField(Order = 7)] public uint AfterGuideEntranceID;
    [HsrField(Order = 5)] public uint InitEntranceID;
    [HsrField(Order = 8)] public bool IsHaveResidentPart;
    [HsrField(Order = 9)] public bool IsQuickStart;
    [HsrField(Order = 0)] public uint ContentID;
    public override uint GetId() => unchecked((uint)(ContentID));
}
