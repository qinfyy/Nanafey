using Ellen.Proto;
using Google.Protobuf;

namespace Ellen.Gateway.Handlers;

public static class MissionHandler
{
    public static void OnGetMissionDataCsReq(GatewaySession session, byte[] bytes)
    { GetMissionDataCsReq.Parser.ParseFrom(bytes); session.Send(CmdIds.GetMissionDataScRsp, session.Player!.Missions.ToProto()); }
    public static void OnGetMissionStatusCsReq(GatewaySession session, byte[] bytes)
    {
        session.Send(CmdIds.GetMissionStatusScRsp, session.Player!.Missions.Status(GetMissionStatusCsReq.Parser.ParseFrom(bytes)));
    }
    public static void OnContentPackageGetDataCsReq(GatewaySession session, byte[] bytes)
    {
        ContentPackageGetDataCsReq.Parser.ParseFrom(bytes);
        session.Send(CmdIds.ContentPackageGetDataScRsp, new ContentPackageGetDataScRsp { Data = session.Player!.Missions.ContentPackages() });
    }
    public static void OnGetMainMissionCustomValueCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetMainMissionCustomValueCsReq.Parser.ParseFrom(bytes); GetMainMissionCustomValueScRsp result = new();
        foreach (uint id in request.MainMissionIdList.Distinct())
            result.MainMissionList.Add(new MainMission { Id = id, Status = session.Player!.Missions.MainStatus(id) });
        session.Send(CmdIds.GetMainMissionCustomValueScRsp, result);
    }
    public static void OnGetTutorialCsReq(GatewaySession session, byte[] bytes)
    { GetTutorialCsReq.Parser.ParseFrom(bytes); GetTutorialScRsp result = new(); result.TutorialList.Add(session.Player!.Tutorials.Tutorials()); session.Send(CmdIds.GetTutorialScRsp, result); }
    public static void OnUnlockTutorialCsReq(GatewaySession session, byte[] bytes)
    { var request = UnlockTutorialCsReq.Parser.ParseFrom(bytes); session.Send(CmdIds.UnlockTutorialScRsp, new UnlockTutorialScRsp { Tutorial = session.Player!.Tutorials.Complete(request.TutorialId) }); }
    public static void OnFinishTutorialCsReq(GatewaySession session, byte[] bytes)
    { var request = FinishTutorialCsReq.Parser.ParseFrom(bytes); session.Send(CmdIds.FinishTutorialScRsp, new FinishTutorialScRsp { Tutorial = session.Player!.Tutorials.Complete(request.TutorialId) }); }
    public static void OnGetTutorialGuideCsReq(GatewaySession session, byte[] bytes)
    { GetTutorialGuideCsReq.Parser.ParseFrom(bytes); GetTutorialGuideScRsp result = new(); result.TutorialGuideList.Add(session.Player!.Tutorials.Guides()); session.Send(CmdIds.GetTutorialGuideScRsp, result); }
    public static void OnUnlockTutorialGuideCsReq(GatewaySession session, byte[] bytes)
    {
        var request = UnlockTutorialGuideCsReq.Parser.ParseFrom(bytes);
        session.Send(CmdIds.UnlockTutorialGuideScRsp, new UnlockTutorialGuideScRsp { TutorialGuide = session.Player!.Tutorials.CompleteGuide(request.GroupId, request.Type) });
    }
    public static void OnFinishTutorialGuideCsReq(GatewaySession session, byte[] bytes)
    {
        var request = FinishTutorialGuideCsReq.Parser.ParseFrom(bytes);
        session.Send(CmdIds.FinishTutorialGuideScRsp, new FinishTutorialGuideScRsp { TutorialGuide = session.Player!.Tutorials.CompleteGuide(request.GroupId, request.Type), Reward = new ItemList() });
    }
}
