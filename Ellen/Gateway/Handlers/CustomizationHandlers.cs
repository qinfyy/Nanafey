using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class CustomizationHandlers
{
    internal static void OnGetPlayerAvatarReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetPlayerAvatarReq>(body);
        session.SendProto(CmdId.GetPlayerAvatarRsp, session.Player!.Customization.BuildAvatarData());
    }
}
