using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class GuideHandlers
{
    internal static void OnGetAdventureGuideDataReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetAdventureGuideDataReq>(body);
        session.SendProto(CmdId.GetAdventureGuideDataRsp, new GetAdventureGuideDataRsp
        {
            Retcode = Retcode.RetSucc, ActionGuideProgress = new(), DailyActivityProgress = new()
        });
    }
}
