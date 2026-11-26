// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StroyLineTrialAvatarDataRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint[] TrialAvatarList = [];
    [HsrField(Order = 2)] public uint[] InitTrialAvatarList = [];
    [HsrField(Order = 4)] public uint CaptainAvatarID;
    [HsrField(Order = 0)] public uint StoryLineID;
    [HsrField(Order = 3)] public bool SkipJoinLineup;
    public override uint GetId() => unchecked((uint)(StoryLineID));
}
