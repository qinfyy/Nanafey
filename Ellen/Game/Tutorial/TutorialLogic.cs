using Ellen.Resources;
using Ellen.Resources.Tables;
using Ellen.Proto;
using TutorialProto = Ellen.Proto.Tutorial;

namespace Ellen.Game.Tutorial;

public sealed class TutorialLogic(Player player) : PlayerLogicBase(player)
{
    public IEnumerable<TutorialProto> Tutorials() => GameTableCatalog.Instance.GetTable<TutorialDataExcel>().Rows.Select(row => row.TutorialID)
        .Concat(Player.SaveData.Missions.UnlockedTutorials).Concat(Player.SaveData.Missions.FinishedTutorials)
        .Where(id => id != 0).Distinct().Order().Select(Complete);
    public IEnumerable<TutorialGuide> Guides() => GameTableCatalog.Instance.GetTable<TutorialGuideGroupExcel>().Rows.Select(row => row.GroupID)
        .Concat(Player.SaveData.Missions.FinishedTutorialGuides).Where(id => id != 0).Distinct().Order()
        .Select(id => CompleteGuide(id, TutorialGuideType.TutorialGuideDefault));
    // 普通教程和指引全部完成，查询与解锁/完成回执使用同一状态，不触发教学或结算奖励。
    public TutorialProto Complete(uint id)
    {
        if (id == 0) throw new PlayerActionException(1, "教程 ID 无效。");
        return new TutorialProto { Id = id, Status = TutorialStatus.TutorialFinish };
    }
    public TutorialGuide CompleteGuide(uint id, TutorialGuideType type)
    {
        if (id == 0 || (int)type is < 0 or > 1) throw new PlayerActionException(1, "指引 ID 或类型无效。");
        return new TutorialGuide { Id = id, Type = type, Status = TutorialStatus.TutorialFinish };
    }
}
