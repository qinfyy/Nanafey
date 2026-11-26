using Ellen.Configuration;
using Ellen.Resources;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Config.Scene.Models;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Scene;

public sealed class SceneGroupManager(SceneLogic scene)
{
    internal static bool IsDeleted(SceneGroup group) => group.Instance.IsDelete || group.Common?.IsDelete == true;
    public bool ShouldLoad(MapEntryRow entry, uint dimension, SceneGroup group)
    {
        if (IsDeleted(group)) return false;
        var info = group.Info;
        if (MissionCondition(info.UnloadCondition) || MissionCondition(info.ForceUnloadCondition) ||
            MissionCondition(group.Common?.UnloadCondition) || MissionCondition(group.Common?.ForceUnloadCondition)) return false;
        if (!(group.Common?.IsHoyoGroup ?? info.IsHoyoGroup)) return (group.Common?.LoadOnInitial ?? info.LoadOnInitial) || MissionCondition(info.LoadCondition);
        return (group.Common?.Category ?? info.Category) switch
        {
            GroupCategory.Normal => SavedValueCondition(entry, dimension, info.SavedValueCondition),
            GroupCategory.Mission => !Config.GameData.CompleteAllMissions && MissionCondition(info.LoadCondition),
            GroupCategory.Atmosphere => AtmosphereCondition(entry, dimension, info.AtmosphereCondition),
            GroupCategory.System => SystemCondition(group.Common?.SystemUnlockCondition ?? info.SystemUnlockCondition),
            _ => false
        };
    }
    private bool MissionCondition(LevelGroupMissionConditionSet? set) => set is not null && set.Conditions.Length > 0 &&
        (set.Operation == LevelGroupMissionConditionOperation.And ? set.Conditions.All(scene.Owner.Missions.Matches) : set.Conditions.Any(scene.Owner.Missions.Matches));
    private bool SystemCondition(LevelGroupSystemUnlockConditionSet? set)
    {
        if (set is null || set.Conditions.Length == 0) return false;
        var groups = GameTableCatalog.Instance.GetTable<GroupSystemUnlockDataExcel>();
        return Evaluate(set.Operation, set.Conditions.Select(id => groups.GetRowById(id) is { } group && IsUnlocked(group.UnlockID)));
    }
    private bool IsUnlocked(uint id)
    {
        if (Config.GameData.CompleteAllMissions) return true;
        var rule = GameTableCatalog.Instance.GetTable<FuncUnlockDataExcel>().GetRowById(id);
        return rule is not null && rule.Conditions.All(condition =>
        {
            uint.TryParse(condition.Param, out uint value);
            return condition.Type switch
            {
                ConditionType.PlayerLevel => scene.Owner.SaveData.Profile.Level >= value,
                ConditionType.WorldLevel => scene.Owner.SaveData.Profile.WorldLevel >= value,
                ConditionType.FinishMainMission or ConditionType.RealFinishMainMission => scene.Owner.Missions.MainFinished(value),
                ConditionType.FinishSubMission or ConditionType.RealFinishSubMission => scene.Owner.Missions.SubFinished(value),
                ConditionType.InStoryLine => value == 0,
                _ => false
            };
        });
    }
    private bool SavedValueCondition(MapEntryRow entry, uint dimension, LevelGroupSavedValueConditionSet? set)
    {
        if (set is null || set.Conditions.Length == 0) return true;
        var values = scene.Map.SavedValues(entry, dimension);
        return Evaluate(set.Operation, set.Conditions.Select(condition => Compare(values.GetValueOrDefault(condition.SavedValueName), condition.Operation, condition.Value)));
    }
    private bool AtmosphereCondition(MapEntryRow entry, uint dimension, LevelGroupAtmosphereLoadConditionSet? set)
    {
        if (set is null || set.Conditions.Length == 0) return false;
        var values = scene.Map.SavedValues(entry, dimension);
        return Evaluate(set.Operation, set.Conditions.Select(condition => condition switch
        {
            LevelGroupAtmosphereMainMissionCompleteCondition main => scene.Owner.Missions.MainFinished(main.MainMissionID),
            LevelGroupSubMissionCompleteCondition sub => scene.Owner.Missions.SubFinished(sub.SubMissionID),
            LevelGroupAtmosphereSavedValueCondition saved => Compare(values.GetValueOrDefault(saved.SavedValueName), saved.Operation, saved.Value),
            _ => false
        }));
    }
    internal static bool Evaluate(LogicOperationType operation, IEnumerable<bool> values)
    {
        bool[] results = values.ToArray();
        return operation switch { LogicOperationType.And => results.All(value => value), LogicOperationType.Or => results.Any(value => value),
            LogicOperationType.Not => results.Length == 1 && !results[0], _ => false };
    }
    internal static bool Compare(long current, CompareType operation, long expected) => operation switch
    {
        CompareType.Greater => current > expected, CompareType.GreaterEqual => current >= expected, CompareType.NotEqual => current != expected,
        CompareType.Equal => current == expected, CompareType.LessEqual => current <= expected, CompareType.Less => current < expected, _ => false
    };
}
