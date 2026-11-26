// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MultiplePathAvatarConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public ConditionParam[] UnlockConditions = [];
    [HsrField(Order = 8)] public string ChangeConfigPath = "";
    [HsrField(Order = 0)] public uint AvatarID;
    [HsrField(Order = 4)] public bool AllowRepeatUnlockReward;
    [HsrField(Order = 3)] public bool IsEarlyUnlock;
    [HsrField(Order = 5)] public uint BaseAvatarID;
    [HsrField(Order = 1)] public GenderType Gender;
    [HsrField(Order = 6)] public HsrTextId Desc;
    [HsrField(Order = 7)] public HsrTextId UnlockToast;
    public override uint GetId() => unchecked((uint)(AvatarID));
}
