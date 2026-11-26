// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class HeartDialScriptRow : ExcelRowBase
{
    [HsrField(Order = 5)] public HeartDialEmoType[] MissingEmoList = [];
    [HsrField(Order = 4)] public HeartDialStepType[] StepList = [];
    [HsrField(Order = 3)] public CPONHFKDDDF[] TotalEmoInfoList = [];
    [HsrField(Order = 9)] public uint UnLockDialogueID;
    [HsrField(Order = 8)] public uint LockDialogueID;
    [HsrField(Order = 2)] public uint RaidID;
    [HsrField(Order = 6)] public uint MissingDialogueID;
    [HsrField(Order = 1)] public HeartDialEmoType DefaultEmoType;
    [HsrField(Order = 7)] public uint FullDialogueID;
    [HsrField(Order = 0)] public uint ScriptID;
    [HsrField(Order = 10)] public uint ControlDialogueID;
    public override uint GetId() => unchecked((uint)(ScriptID));
}
