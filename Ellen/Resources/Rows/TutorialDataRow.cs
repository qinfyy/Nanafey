// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TutorialDataRow : ExcelRowBase
{
    [HsrField(Order = 4)] public string TutorialJsonPath = "";
    [HsrField(Order = 5)] public TutorialTriggerParam[] TriggerParams = [];
    [HsrField(Order = 6)] public TutorialTriggerParam[] FinishTriggerParams = [];
    [HsrField(Order = 3)] public bool CanInterrupt;
    [HsrField(Order = 0)] public uint TutorialID;
    [HsrField(Order = 1)] public uint Priority;
    [HsrField(Order = 2)] public TutorialRestoreType RestoreType;
    public override uint GetId() => unchecked((uint)(TutorialID));
}
