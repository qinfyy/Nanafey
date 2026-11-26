// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StageRow : ExcelRowBase
{
    // 以下仅为原生运行时派生状态，不属于 bytes：_ProcessedSubLevelGraphList, _ProcessedTemplateVariables, _ProcessedCustomStringList。
    [HsrField(Order = 9)] public KHBIBLMGMGC[] SubLevelGraphs = [];
    [HsrField(Order = 20)] public uint[] TrialAvatarList = [];
    [HsrField(Order = 7)] public string[] StageAbilityConfig = [];
    [HsrField(Order = 11)] public StageMonsterWave[] MonsterList = [];
    [HsrField(Order = 6)] public string LevelGraphPath = "";
    [HsrField(Order = 12)] public string[] LevelLoseCondition = [];
    [HsrField(Order = 10)] public PJECBIOOJKI[] StageConfigData = [];
    [HsrField(Order = 13)] public string[] LevelWinCondition = [];
    [HsrField(Order = 2)] public HsrTextId StageName;
    [HsrField(Order = 5)] public uint EliteGroup;
    [HsrField(Order = 0)] public uint StageID;
    [HsrField(Order = 1)] public StageType StageType;
    [HsrField(Order = 3)] public uint HardLevelGroup;
    [HsrField(Order = 8)] public uint BattleScoringGroup;
    [HsrField(Order = 14)] public bool ForbidAutoBattle;
    [HsrField(Order = 16)] public bool Release;
    [HsrField(Order = 15)] public bool ForbidViewMode;
    [HsrField(Order = 19)] public bool ResetBattleSpeed;
    [HsrField(Order = 17)] public bool ForbidExitBattle;
    [HsrField(Order = 18)] public float MonsterWarningRatio;
    [HsrField(Order = 4)] public uint Level;
    public override uint GetId() => unchecked((uint)(StageID));
}
