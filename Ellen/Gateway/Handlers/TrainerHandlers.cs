using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class TrainerHandlers
{
    internal static void OnGetTrainerDataReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetTrainerDataReq>(body);
        session.SendProto(CmdId.GetTrainerDataRsp, session.Player!.Roster.BuildTrainerData());
    }
}
