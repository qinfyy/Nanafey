using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class MailHandlers
{
    internal static void OnGetMailReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetMailReq>(body);
        session.SendProto(CmdId.GetMailRsp, new GetMailRsp { Retcode = Retcode.RetSucc, IsEnd = true });
    }
}
