using Ellen.Database;
using Ellen.Proto;
using Ellen.Game;

namespace Ellen.Gateway.Handlers;

public static class FriendHandler
{
    private const uint ServerConsoleUid = 99;
    private static Player RequirePlayer(GatewaySession session) => GameMasterHandler.RequirePlayer(session);
    private static Player? Find(uint uid) => GameDatabase.Instance.GetLoadedPlayers().FirstOrDefault(player => player.Uid == uid);
    private static PlayerSimpleInfo Simple(Player player) => new()
    {
        Uid = player.Uid, Nickname = player.SaveData.Profile.Nickname, Level = player.SaveData.Profile.Level,
        HeadIcon = player.SaveData.Profile.HeadIcon, Signature = player.SaveData.Profile.Signature,
        ChatBubble = player.SaveData.Profile.ChatBubble, PersonalCard = player.SaveData.Profile.PersonalCard,
        Gender = (uint)player.SaveData.Profile.Gender,
        OnlineStatus = player.Session is { IsClosed: false, IsLoggedIn: true } ? FriendOnlineStatus.Online : FriendOnlineStatus.Offline
    };
    private static PlayerSimpleInfo ServerConsole() => new()
    {
        Uid = ServerConsoleUid, Nickname = "Ellen", Signature = "游戏内指令", Level = 70, HeadIcon = 202001,
        OnlineStatus = FriendOnlineStatus.Online, Platform = PlatformType.Pc,
        HeadIconFrameInfo = new HeadIconFrame { HeadIconFrameLimitedTime = int.MaxValue, HeadIconFrameId = 0 }
    };
    private static void Pair(Player a, Player b, Action action)
    {
        Player first = a.Uid <= b.Uid ? a : b, second = ReferenceEquals(first, a) ? b : a;
        lock (first.SyncRoot) lock (second.SyncRoot) action();
    }
    private static void Set(uint[] source, uint uid, bool add, out uint[] updated)
    {
        var values = source.ToHashSet(); if (add) values.Add(uid); else values.Remove(uid);
        updated = values.Order().ToArray();
    }
    public static void OnGetFriendListInfoCsReq(GatewaySession session, byte[] bytes)
    {
        GetFriendListInfoCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session); GetFriendListInfoScRsp response = new();
        response.FriendList.Add(new FriendListInfo { SimpleInfo = ServerConsole(), SentTime = 0, IsMarked = true, PlayingState = PlayingState.None });
        lock (player.SyncRoot)
            foreach (uint uid in player.SaveData.Friends.FriendUids)
                if (uid != ServerConsoleUid && Find(uid) is { } friend) response.FriendList.Add(new FriendListInfo { SimpleInfo = Simple(friend) });
        session.Send(CmdIds.GetFriendListInfoScRsp, response);
    }
    public static void OnGetFriendApplyListInfoCsReq(GatewaySession session, byte[] bytes)
    {
        GetFriendApplyListInfoCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session); GetFriendApplyListInfoScRsp response = new();
        lock (player.SyncRoot)
        {
            response.SendApplyList.Add(player.SaveData.Friends.OutgoingUids);
            foreach (uint uid in player.SaveData.Friends.IncomingUids)
                if (Find(uid) is { } friend) response.FriendApplyList.Add(new FriendApplyInfo { SimpleInfo = Simple(friend), ApplyTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
        }
        session.Send(CmdIds.GetFriendApplyListInfoScRsp, response);
    }
    public static void OnGetFriendRecommendListInfoCsReq(GatewaySession session, byte[] bytes)
    {
        GetFriendRecommendListInfoCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session); GetFriendRecommendListInfoScRsp response = new();
        var known = player.SaveData.Friends.FriendUids.Concat(player.SaveData.Friends.IncomingUids).Concat(player.SaveData.Friends.OutgoingUids)
            .Append(player.Uid).Append(ServerConsoleUid).ToHashSet();
        foreach (var friend in GameDatabase.Instance.GetLoadedPlayers().Where(item => !known.Contains(item.Uid)).Take(20))
            response.FriendRecommendList.Add(new FriendRecommendInfo { SimpleInfo = Simple(friend) });
        session.Send(CmdIds.GetFriendRecommendListInfoScRsp, response);
    }
    public static void OnApplyFriendCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ApplyFriendCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session); var target = Find(request.Uid);
        uint retcode = 1;
        if (target is not null && !ReferenceEquals(player, target)) Pair(player, target, () =>
        {
            var mine = player.SaveData.Friends; var theirs = target.SaveData.Friends;
            if (!mine.FriendUids.Contains(target.Uid) && !mine.OutgoingUids.Contains(target.Uid) && mine.FriendUids.Length < 100)
            {
                Set(mine.OutgoingUids, target.Uid, true, out mine.OutgoingUids); Set(theirs.IncomingUids, player.Uid, true, out theirs.IncomingUids);
                player.MarkDirty(); target.MarkDirty(); player.Save(); target.Save(); retcode = 0;
                if (target.Session is { IsClosed: false, IsLoggedIn: true }) target.Send(CmdIds.SyncApplyFriendScNotify, new SyncApplyFriendScNotify { FriendApplyInfo = new FriendApplyInfo { SimpleInfo = Simple(player), ApplyTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() } });
            }
        });
        session.Send(CmdIds.ApplyFriendScRsp, new ApplyFriendScRsp { Uid = request.Uid, Retcode = retcode });
    }
    public static void OnHandleFriendCsReq(GatewaySession session, byte[] bytes)
    {
        var request = HandleFriendCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session); var target = Find(request.Uid);
        uint retcode = 1;
        if (target is not null && !ReferenceEquals(player, target)) Pair(player, target, () =>
        {
            var mine = player.SaveData.Friends; var theirs = target.SaveData.Friends;
            if (mine.IncomingUids.Contains(target.Uid))
            {
                Set(mine.IncomingUids, target.Uid, false, out mine.IncomingUids); Set(theirs.OutgoingUids, player.Uid, false, out theirs.OutgoingUids);
                if (request.HandleResult) { Set(mine.FriendUids, target.Uid, true, out mine.FriendUids); Set(theirs.FriendUids, player.Uid, true, out theirs.FriendUids); }
                player.MarkDirty(); target.MarkDirty(); player.Save(); target.Save(); retcode = 0;
                if (target.Session is { IsClosed: false, IsLoggedIn: true }) target.Send(CmdIds.SyncHandleFriendScNotify,
                    new SyncHandleFriendScNotify { Uid = player.Uid, HandleResult = request.HandleResult, HandleFriendInfo = request.HandleResult ? new FriendListInfo { SimpleInfo = Simple(player) } : null });
            }
        });
        session.Send(CmdIds.HandleFriendScRsp, new HandleFriendScRsp { Uid = request.Uid, HandleResult = request.HandleResult, Retcode = retcode,
            HandleFriendInfo = retcode == 0 && request.HandleResult ? new FriendListInfo { SimpleInfo = Simple(target!) } : null });
    }
    public static void OnDeleteFriendCsReq(GatewaySession session, byte[] bytes)
    {
        var request = DeleteFriendCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session); var target = Find(request.Uid); uint retcode = 1;
        if (target is not null && !ReferenceEquals(player, target)) Pair(player, target, () =>
        {
            var mine = player.SaveData.Friends; var theirs = target.SaveData.Friends;
            if (mine.FriendUids.Contains(target.Uid))
            {
                Set(mine.FriendUids, target.Uid, false, out mine.FriendUids); Set(theirs.FriendUids, player.Uid, false, out theirs.FriendUids);
                player.MarkDirty(); target.MarkDirty(); player.Save(); target.Save(); retcode = 0;
                if (target.Session is { IsClosed: false, IsLoggedIn: true }) target.Send(CmdIds.SyncDeleteFriendScNotify, new SyncDeleteFriendScNotify { Uid = player.Uid });
            }
        });
        session.Send(CmdIds.DeleteFriendScRsp, new DeleteFriendScRsp { Uid = request.Uid, Retcode = retcode });
    }
}
