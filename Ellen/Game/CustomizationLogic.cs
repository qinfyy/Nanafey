using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class CustomizationLogic(Player player) : PlayerLogicBase(player)
{
    private CustomizationCompBin Data => Player.SaveData.CustomizationComp;

    public GetPlayerAvatarRsp BuildAvatarData()
    {
        Player.RequireLock();
        GetPlayerAvatarRsp response = new() { Retcode = Retcode.RetSucc, CurrentAvatarId = Data.CurrentAvatarId };
        response.UnlockedAvatarIds.AddRange(Data.UnlockedAvatarIds);
        return response;
    }
}
