using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class ChsHandlers
{
    internal static void OnGetChsPlayerTeamReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetChsPlayerTeamReq>(body);
        session.SendProto(CmdId.GetChsPlayerTeamRsp, session.Player!.ChsTeams.BuildTeams());
    }

    internal static void OnGetChsMatchDataReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetChsMatchDataReq>(body);
        session.SendProto(CmdId.GetChsMatchDataRsp, new GetChsMatchDataRsp { Retcode = Retcode.RetSucc, MatchInfo = new() });
    }
}
