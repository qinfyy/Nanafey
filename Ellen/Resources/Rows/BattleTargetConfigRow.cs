// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class BattleTargetConfigRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint[] HintStep = [];
    [HsrField(Order = 2)] public string AbilityName = "";
    [HsrField(Order = 10)] public uint[] MultiTarget = [];
    [HsrField(Order = 11)] public BattleTargetIconType[] MultiTargetIconType = [];
    [HsrField(Order = 14)] public uint IconNum;
    [HsrField(Order = 12)] public bool ShowInScoreCounter;
    [HsrField(Order = 15)] public bool SkipWhenSuccessOnEnterBattle;
    [HsrField(Order = 7)] public bool IsFixableHeight;
    [HsrField(Order = 9)] public HsrTextId TargetNameSimple;
    [HsrField(Order = 1)] public BattleTargetConfigType Type;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 13)] public BattleTargetIconType IconType;
    [HsrField(Order = 4)] public uint TargetParam;
    [HsrField(Order = 8)] public HsrTextId TargetName;
    [HsrField(Order = 3)] public ParamType ParamType;
    [HsrField(Order = 6)] public uint IsShowProgress;
    public override uint GetId() => unchecked((uint)(ID));
}
