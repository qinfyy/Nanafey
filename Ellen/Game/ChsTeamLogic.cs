using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class ChsTeamLogic(Player player) : PlayerLogicBase(player)
{
    private const uint DefaultTeamSpriteCount = 8;

    public override void OnLoad()
    {
        if (Player.SaveData.ChsTeams is not null) return;
        ChsTeamSaveData data = new() { TeamSpriteCount = DefaultTeamSpriteCount };
        // 新玩家也需要索引 0 的编队，列表不能为空。
        data.Teams.Add(new());
        Player.SaveData.ChsTeams = data;
        Player.MarkDirty();
    }

    public GetChsPlayerTeamRsp BuildTeams()
    {
        Player.RequireLock();
        var data = Player.SaveData.ChsTeams!;
        GetChsPlayerTeamRsp response = new() { Retcode = Retcode.RetSucc, TeamSpriteCount = data.TeamSpriteCount };
        foreach (var team in data.Teams) response.TeamList.Add(new() { Index = team.Index, Name = team.Name });
        return response;
    }
}
