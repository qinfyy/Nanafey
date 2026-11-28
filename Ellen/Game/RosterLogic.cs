using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class RosterLogic(Player player) : PlayerLogicBase(player)
{
    // 本地初始精灵，已确认出现在 0.75.2 精灵配置中。
    private const uint StarterSpriteId = 270200;

    public override void OnLoad()
    {
        var data = Player.SaveData.Roster ??= new() { SpriteIds = { StarterSpriteId } };
        if (data.TrainerIds.Contains(PlayerBasicLogic.StarterActorId)) return;
        data.TrainerIds.Insert(0, PlayerBasicLogic.StarterActorId);
        Player.MarkDirty();
    }

    public GetTrainerDataRsp BuildTrainerData()
    {
        Player.RequireLock();
        GetTrainerDataRsp response = new() { Retcode = Retcode.RetSucc };
        foreach (uint id in Player.SaveData.Roster!.TrainerIds) response.TrainerList.Add(new() { TrainerId = id });
        return response;
    }

    public GetSpriteDataRsp BuildSpriteData()
    {
        Player.RequireLock();
        GetSpriteDataRsp response = new() { Retcode = Retcode.RetSucc };
        foreach (uint id in Player.SaveData.Roster!.SpriteIds) response.SpriteList.Add(new() { SpriteId = id });
        return response;
    }
}
