// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MazeBuffRow : ExcelRowBase
{
    [HsrField(Order = 10)] public string BuffIcon = "";
    [HsrField(Order = 5)] public string ModifierName = "";
    [HsrField(Order = 8)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 7)] public string InBattleBindingKey = "";
    [HsrField(Order = 15)] public string BuffEffect = "";
    [HsrField(Order = 14)] public HsrTextId BuffDescBattle;
    [HsrField(Order = 2)] public uint BuffRarity;
    [HsrField(Order = 1)] public uint BuffSeries;
    [HsrField(Order = 12)] public HsrTextId BuffDesc;
    [HsrField(Order = 11)] public HsrTextId BuffName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 16)] public MazeBuffType MazeBuffType;
    [HsrField(Order = 3)] public uint Lv;
    [HsrField(Order = 9)] public uint BuffDescParamByAvatarSkillID;
    [HsrField(Order = 18)] public EnumStatusType MazeBuffIconType;
    [HsrField(Order = 21)] public bool IsDisplayEnvInLevel;
    [HsrField(Order = 13)] public HsrTextId BuffSimpleDesc;
    [HsrField(Order = 6)] public MazeBuffInBattleBindingType InBattleBindingType;
    [HsrField(Order = 20)] public MazeBuffDisplayType DisplayType;
    [HsrField(Order = 4)] public uint LvMax;
    [HsrField(Order = 17)] public MazeBuffUseType UseType;
    [HsrField(Order = 19)] public uint MazeBuffPool;
    public override uint GetId() => unchecked((uint)(ID * 10 + Lv));
}
