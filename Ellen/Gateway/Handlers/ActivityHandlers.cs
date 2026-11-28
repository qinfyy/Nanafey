using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class ActivityHandlers
{
    internal static void OnGetPataActivityReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetPataActivityReq>(body);
        session.SendProto(CmdId.GetPataActivityRsp, new GetPataActivityRsp { Retcode = Retcode.RetSucc });
    }
}
