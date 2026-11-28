using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class ChsTeamLogic(Player player) : PlayerLogicBase(player)
{
    private ChsTeamCompBin Data => Player.SaveData.ChsTeamComp;

    public GetChsPlayerTeamRsp BuildTeams()
    {
        Player.RequireLock();
        GetChsPlayerTeamRsp response = new() { Retcode = Retcode.RetSucc, TeamSpriteCount = Data.TeamSpriteCount };
        foreach (var team in Data.Teams) response.TeamList.Add(new() { Index = team.Index, Name = team.Name });
        return response;
    }
}
