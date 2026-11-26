// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightDivisionStageRow : ExcelRowBase
{
    [HsrField(Order = 3)] public string[] UniqueEnvironmentDescList = [];
    [HsrField(Order = 4)] public string[] EnvironmentDescList = [];
    [HsrField(Order = 1)] public uint[] AffixChooseNumList = [];
    [HsrField(Order = 2)] public uint[] EnvironmentBuffList = [];
    [HsrField(Order = 10)] public string JsonPath = "";
    [HsrField(Order = 11)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 14)] public HsrFixPoint LevelBaseAttackMultiRatio;
    [HsrField(Order = 9)] public uint ExpModify;
    [HsrField(Order = 6)] public uint ScoreRule;
    [HsrField(Order = 5)] public uint EnemyDifficultyLevel;
    [HsrField(Order = 12)] public uint BinaryNodeDiffAddRule;
    [HsrField(Order = 7)] public uint OCScoreRule;
    [HsrField(Order = 0)] public uint DivisionID;
    [HsrField(Order = 15)] public HsrFixPoint LevelBaseCounterMultiRatio;
    [HsrField(Order = 8)] public uint WeeklyScoreModify;
    [HsrField(Order = 13)] public HsrFixPoint LevelBaseHPMultiRatio;
    public override uint GetId() => unchecked((uint)((int)DivisionID));
}
