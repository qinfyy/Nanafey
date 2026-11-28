using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class RosterLogic(Player player) : PlayerLogicBase(player)
{
    private RosterCompBin Data => Player.SaveData.RosterComp;

    public GetTrainerDataRsp BuildTrainerData()
    {
        Player.RequireLock();
        GetTrainerDataRsp response = new() { Retcode = Retcode.RetSucc };
        foreach (uint id in Data.TrainerIds) response.TrainerList.Add(new() { TrainerId = id });
        return response;
    }

    public GetSpriteDataRsp BuildSpriteData()
    {
        Player.RequireLock();
        GetSpriteDataRsp response = new() { Retcode = Retcode.RetSucc };
        foreach (uint id in Data.SpriteIds) response.SpriteList.Add(new() { SpriteId = id });
        return response;
    }
}
