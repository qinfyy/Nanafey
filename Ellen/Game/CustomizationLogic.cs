using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class CustomizationLogic(Player player) : PlayerLogicBase(player)
{
    private const uint DefaultAvatarId = 51002;

    public override void OnLoad()
    {
        if (Player.SaveData.Customization is not null) return;
        CustomizationSaveData data = new() { CurrentAvatarId = DefaultAvatarId };
        data.UnlockedAvatarIds.Add(DefaultAvatarId);
        Player.SaveData.Customization = data;
        Player.MarkDirty();
    }

    public GetPlayerAvatarRsp BuildAvatarData()
    {
        Player.RequireLock();
        var data = Player.SaveData.Customization!;
        GetPlayerAvatarRsp response = new() { Retcode = Retcode.RetSucc, CurrentAvatarId = data.CurrentAvatarId };
        response.UnlockedAvatarIds.AddRange(data.UnlockedAvatarIds);
        return response;
    }
}
