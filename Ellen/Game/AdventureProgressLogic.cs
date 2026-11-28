using AbcDumper.Proto;

namespace Ellen.Game;

public sealed class AdventureProgressLogic(Player player) : PlayerLogicBase(player)
{
    public GetTeleportRsp GetTeleports()
    {
        Player.RequireLock();
        GetTeleportRsp response = new() { Retcode = Retcode.RetSucc };
        response.TeleportIdList.AddRange(Player.SaveData.UnlockedTeleports);
        return response;
    }
}
