using Ellen.Game;
using Ellen.Proto;
using Google.Protobuf;

namespace Ellen.Gateway.Handlers;

public static class LineupHandler
{
    public static void OnGetAllLineupDataCsReq(GatewaySession session, byte[] bytes)
    {
        GetAllLineupDataCsReq.Parser.ParseFrom(bytes); var lineups = session.Player!.Lineups;
        GetAllLineupDataScRsp result = new() { CurIndex = lineups.CurrentIndex }; result.LineupList.Add(lineups.All()); session.Send(CmdIds.GetAllLineupDataScRsp, result);
    }
    public static void OnGetCurLineupDataCsReq(GatewaySession session, byte[] bytes)
    {
        GetCurLineupDataCsReq.Parser.ParseFrom(bytes); var lineups = session.Player!.Lineups; session.Send(CmdIds.GetCurLineupDataScRsp, new GetCurLineupDataScRsp { Lineup = lineups.ToProto(lineups.Current) });
    }
    public static void OnJoinLineupCsReq(GatewaySession session, byte[] bytes)
    {
        var request = JoinLineupCsReq.Parser.ParseFrom(bytes);
        session.Player!.Lineups.Join(request.Index, request.Slot, request.BaseAvatarId, request.AvatarType, request.ExtraLineupType); var packet = new JoinLineupScRsp(); session.Player!.Save(); session.Send(CmdIds.JoinLineupScRsp, packet);
    }
    public static void OnQuitLineupCsReq(GatewaySession session, byte[] bytes)
    {
        var request = QuitLineupCsReq.Parser.ParseFrom(bytes); Validate(request.ExtraLineupType);
        if ((int)request.AvatarType != 3) throw new PlayerActionException(1, "特殊角色队伍尚未接入。");
        session.Player!.Lineups.Quit(request.Index, request.BaseAvatarId); var packet = new QuitLineupScRsp(); session.Player!.Save(); session.Send(CmdIds.QuitLineupScRsp, packet);
    }
    public static void OnReplaceLineupCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ReplaceLineupCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Lineups.Replace(request);
        session.Send(CmdIds.ReplaceLineupScRsp, new ReplaceLineupScRsp { CurrentRegularTeamIndex = player.Lineups.CurrentIndex });
    }
    public static void OnSwapLineupCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SwapLineupCsReq.Parser.ParseFrom(bytes); Validate(request.ExtraLineupType);
        session.Player!.Lineups.Swap(request.Index, request.SrcSlot, request.DstSlot); var packet = new SwapLineupScRsp(); session.Player!.Save(); session.Send(CmdIds.SwapLineupScRsp, packet);
    }
    public static void OnSwitchLineupIndexCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SwitchLineupIndexCsReq.Parser.ParseFrom(bytes); session.Player!.Lineups.Switch(request.Index); var packet = new SwitchLineupIndexScRsp { Index = request.Index }; session.Player!.Save(); session.Send(CmdIds.SwitchLineupIndexScRsp, packet);
    }
    public static void OnChangeLineupLeaderCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ChangeLineupLeaderCsReq.Parser.ParseFrom(bytes); session.Player!.Lineups.SetLeader(request.Slot); var packet = new ChangeLineupLeaderScRsp { Slot = request.Slot }; session.Player!.Save(); session.Send(CmdIds.ChangeLineupLeaderScRsp, packet);
    }
    public static void OnSetLineupNameCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetLineupNameCsReq.Parser.ParseFrom(bytes); session.Player!.Lineups.Rename(request.Index, request.Name);
        var packet = new SetLineupNameScRsp { Index = request.Index, Name = session.Player.Lineups.Get(request.Index).Name }; session.Player!.Save(); session.Send(CmdIds.SetLineupNameScRsp, packet);
    }
    private static void Validate(ExtraLineupType extra) { if ((int)extra != 0) throw new PlayerActionException(1, "特殊队伍尚未接入。"); }
}
