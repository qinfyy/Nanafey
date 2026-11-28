using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class SpriteHandlers
{
    internal static void OnGetSpriteDataReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetSpriteDataReq>(body);
        session.SendProto(CmdId.GetSpriteDataRsp, session.Player!.Roster.BuildSpriteData());
    }
}
