using Ellen.Configuration;
using Ellen.Database;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Config.Scene.Models;
using Ellen.Resources.Tables;
using MissionProto = Ellen.Proto.Mission;

namespace Ellen.Game.Mission;

public sealed class MissionLogic(Player player) : PlayerLogicBase(player)
{
    private MissionData Data => Player.SaveData.Missions;
    // 全完成模式只覆盖对外任务视图，不推进任务脚本或重复发放奖励。
    public MissionStatus MainStatus(uint id) => id != 0 && Config.GameData.CompleteAllMissions
        ? MissionStatus.MissionFinish : (MissionStatus)Data.MainMissions.GetValueOrDefault(id);
    public MissionStatus SubStatus(uint id) => id != 0 && Config.GameData.CompleteAllMissions
        ? MissionStatus.MissionFinish : (MissionStatus)Data.SubMissions.GetValueOrDefault(id);
    public bool MainFinished(uint id) => MainStatus(id) == MissionStatus.MissionFinish;
    public bool SubFinished(uint id) => SubStatus(id) == MissionStatus.MissionFinish;
    public IEnumerable<uint> FinishedMainMissions() => (Config.GameData.CompleteAllMissions
        ? GameTableCatalog.Instance.GetTable<MainMissionExcel>().Rows.Select(row => row.MainMissionID).Concat(Data.MainMissions.Keys)
        : Data.MainMissions.Keys).Where(MainFinished).Distinct().Order();
    public SceneClientGroupMission SceneInfo(SceneFloor floor, uint dimension)
    {
        SceneClientGroupMission result = new();
        result.FinishedMainMissionIdList.Add(FinishedMainMissions());
        var ids = floor.GetDimensionGroups(dimension).SelectMany(group => new[] { group.Info.LoadCondition, group.Info.UnloadCondition,
            group.Info.ForceUnloadCondition, group.Common?.UnloadCondition, group.Common?.ForceUnloadCondition })
            .Where(set => set is not null).SelectMany(set => set!.Conditions)
            .Where(condition => condition.Type == LevelGroupMissionType.SubMission).Select(condition => condition.ID)
            .Concat(floor.GetDimensionGroups(dimension).Where(group => (group.Common?.LoadSide ?? group.Info.LoadSide) == LevelGroupLoadSide.Client)
                .SelectMany(group => group.Info.AtmosphereCondition?.Conditions ?? []).OfType<LevelGroupSubMissionCompleteCondition>()
                .Select(condition => condition.SubMissionID))
            .Concat(Data.SubMissions.Keys).Where(id => id != 0).Distinct().Order();
        result.MissionList.Add(ids.Select(id => new MissionProto { Id = id, Status = SubStatus(id) }));
        return result;
    }
    public ContentPackageData ContentPackages()
    {
        ContentPackageData result = new();
        foreach (var row in GameTableCatalog.Instance.GetTable<ContentPackageConfigExcel>().Rows.OrderBy(row => row.ContentID))
        {
            bool finished = Config.GameData.CompleteAllMissions || row.MainMissionIDList.Length > 0 && row.MainMissionIDList.All(MainFinished);
            bool started = row.MainMissionIDList.Any(id => Data.MainMissions.GetValueOrDefault(id) != 0);
            result.ContentPackageList.Add(new ContentPackageInfo { ContentId = row.ContentID, Status = (ContentPackageStatus)(finished ? 3 : started ? 2 : 0) });
        }
        return result;
    }
    public bool Matches(LevelGroupMissionCondition condition)
    {
        var status = condition.Type == LevelGroupMissionType.MainMission ? MainStatus(condition.ID) : SubStatus(condition.ID);
        return condition.Phase switch { LevelGroupMissionPhase.Accept => status == MissionStatus.MissionDoing,
            LevelGroupMissionPhase.Finish => status == MissionStatus.MissionFinish, _ => false };
    }
    public GetMissionStatusScRsp Status(GetMissionStatusCsReq request)
    {
        GetMissionStatusScRsp result = new();
        // 客户端还会查询 Config 中的任务 ID，不以是否存在 Excel 行限制状态查询。
        foreach (uint id in request.MainMissionIdList.Distinct())
        {
            var status = MainStatus(id);
            if (status == MissionStatus.MissionFinish) result.FinishedMainMissionIdList.Add(id);
            else if (status is MissionStatus.MissionDoing or MissionStatus.MissionPrepared) result.UnfinishedMainMissionIdList.Add(id);
        }
        foreach (uint id in request.SubMissionIdList.Distinct())
        {
            result.SubMissionStatusList.Add(new MissionProto { Id = id, Status = SubStatus(id) });
        }
        return result;
    }
    public GetMissionDataScRsp ToProto()
    {
        GetMissionDataScRsp result = new(); result.FinishedMainMissionIdList.Add(FinishedMainMissions());
        if (!Config.GameData.CompleteAllMissions)
            result.MissionList.Add(Data.SubMissions.Select(item => new MissionProto { Id = item.Key, Status = SubStatus(item.Key) }));
        return result;
    }
}
