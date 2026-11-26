// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightBinaryNodeRule.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LNLIIMICDMN", Verified = true, UnavailableReason = "")]
public sealed class GridFightBattleScaleExcel : ExcelTableBase<GridFightBinaryNodeRuleConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// public partial class GridFightRatioValue
// {
//     public double Value { get; set; }
// }
//
// [ResourceEntity("GridFightBinaryNodeRule.json")]
// public partial class GridFightBinaryNodeRuleExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Quality { get; set; }
//     public uint PerformLevel { get; set; }
//
//     public override int GetId() => (int)ID;
//
//     public override void Loaded()
//     {
//         GameData.GridFightBinaryNodeRuleData.TryAdd(ID, this);
//     }
// }
//
// [ResourceEntity("GridFightEliteGroup.json")]
// public partial class GridFightEliteGroupExcel : ExcelResource
// {
//     public uint EliteGroup { get; set; }
//     public GridFightRatioValue AttackRatio { get; set; } = new();
//     public GridFightRatioValue DefenceRatio { get; set; } = new();
//     public GridFightRatioValue HPRatio { get; set; } = new();
//     public GridFightRatioValue SpeedRatio { get; set; } = new();
//     public GridFightRatioValue StanceRatio { get; set; } = new();
//
//     public override int GetId() => (int)EliteGroup;
//
//     public override void Loaded()
//     {
//         GameData.GridFightEliteGroupData.TryAdd(EliteGroup, this);
//     }
// }
//
// [ResourceEntity("GridFightEnemyDifficultyLv.json")]
// public partial class GridFightEnemyDifficultyLvExcel : ExcelResource
// {
//     public uint EnemyDifficultyLevel { get; set; }
//     public uint ChapterID { get; set; }
//     public GridFightRatioValue AttackRatio { get; set; } = new();
//     public GridFightRatioValue DefenceRatio { get; set; } = new();
//     public GridFightRatioValue HPRatio { get; set; } = new();
//     public GridFightRatioValue SpeedRatio { get; set; } = new();
//     public GridFightRatioValue StanceRatio { get; set; } = new();
//
//     public override int GetId() => (int)((ChapterID << 16) | EnemyDifficultyLevel);
//
//     public override void Loaded()
//     {
//         GameData.GridFightEnemyDifficultyLvData.TryAdd(ChapterID, []);
//         GameData.GridFightEnemyDifficultyLvData[ChapterID][EnemyDifficultyLevel] = this;
//     }
// }
//
// [ResourceEntity("GridFightStageLevelValue.json")]
// public partial class GridFightStageLevelValueExcel : ExcelResource
// {
//     public uint StageID { get; set; }
//     public uint LevelBaseAttack { get; set; }
//     public uint LevelBaseHP { get; set; }
//
//     public override int GetId() => (int)StageID;
//
//     public override void Loaded()
//     {
//         GameData.GridFightStageLevelValueData.TryAdd(StageID, this);
//     }
// }
//
// [ResourceEntity("GridFightFormationWave.json")]
// public partial class GridFightFormationWaveExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint MaxTeammateCount { get; set; }
//
//     public override int GetId() => (int)ID;
//
//     public override void Loaded()
//     {
//         GameData.GridFightFormationWaveData.TryAdd(ID, this);
//     }
// }
//
// [ResourceEntity("GridFightPenaltyRule.json")]
// public partial class GridFightPenaltyRuleExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint ThresholdPosition { get; set; }
//     public uint ThresholdFailPlayerHPPenalty { get; set; }
//     public uint ThresholdPassBasicPlayerHPPenalty { get; set; }
//     public uint ProgressPenaltyCoefficient { get; set; }
//
//     public override int GetId() => (int)ID;
//
//     public override void Loaded()
//     {
//         GameData.GridFightPenaltyRuleData.TryAdd(ID, this);
//     }
// }
//
// [ResourceEntity("GridFightVictoryBonus.json")]
// public partial class GridFightVictoryBonusExcel : ExcelResource
// {
//     public uint VictoryCount { get; set; }
//     public uint GoldBonus { get; set; }
//     public uint ExtraGroupID { get; set; }
//
//     public override int GetId() => (int)VictoryCount;
//
//     public override void Loaded()
//     {
//         GameData.GridFightVictoryBonusData.TryAdd(VictoryCount, this);
//     }
// }
