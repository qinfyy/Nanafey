using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class AdventureProgressLogic(Player player) : PlayerLogicBase(player)
{
    private AdventureProgressCompBin Data => Player.SaveData.AdventureProgressComp;

    public GetTeleportRsp GetTeleports()
    {
        Player.RequireLock();
        GetTeleportRsp response = new() { Retcode = Retcode.RetSucc };
        response.TeleportIdList.AddRange(Data.UnlockedTeleports);
        return response;
    }
}
