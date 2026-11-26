using Ellen.Configuration;
using Ellen.Database;
using Ellen.Game;
using Ellen.GameMaster;
using Ellen.Proto;

namespace Ellen.Gateway.Handlers;

public static class GameMasterHandler
{
    private const uint ServerConsoleUid = 99;
    internal static Player RequirePlayer(GatewaySession session)
    {
        var player = session.Player ?? throw new PlayerActionException(1, "会话未登录。");
        if (session.IsClosed || !session.IsLoggedIn || !ReferenceEquals(player.Session, session)) throw new PlayerActionException(1, "会话未登录或已被替换。");
        return player;
    }
    internal static GmCommandResult Execute(GatewaySession session, string command)
    {
        RequirePlayer(session);
        return Config.GameMaster.EnableInGame ? GameMasterService.Execute(command, session) : GmCommandResult.Failure("游戏内 GM 已关闭。");
    }
    internal static void Echo(GatewaySession session, GmCommandResult result)
    {
        var player = RequirePlayer(session);
        lock (player.SyncRoot)
        {
            RequirePlayer(session);
            var messages = result.Messages.Where(message => !string.IsNullOrWhiteSpace(message)).Select(message =>
                player.Chat.Record(ServerConsoleUid, player.Uid, new ChatData
                {
                    MessageType = MsgType.CustomText, DetailChatMsgInfo = new DetailChatMessageInfo { Text = message }
                })).ToArray();
            player.Save(); foreach (var message in messages) player.Chat.Notify(message);
        }
    }
    public static void OnGmTalkCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GmTalkCsReq.Parser.ParseFrom(bytes);
        var result = Execute(session, request.Msg);
        session.Send(CmdIds.GmTalkScRsp, new GmTalkScRsp { Retcode = (uint)result.Retcode, CCPKFOKOLJB = string.Join("\n", result.Messages) });
        Echo(session, result);
    }
    public static void OnSendMsgCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SendMsgCsReq.Parser.ParseFrom(bytes); var player = RequirePlayer(session);
        if (request.ChatType != ChatType.Private || request.ToUidList.Count != 1 || request.ToUidList[0] == player.Uid)
            throw new PlayerActionException(1, "私聊目标无效。");
        ChatLogic.Validate(request.ChatData);
        string text = request.ChatData?.DetailChatMsgInfo?.Text?.Trim() ?? "";
        if (request.ToUidList.Contains(ServerConsoleUid) && request.ChatData is { } consoleData)
        {
            lock (player.SyncRoot)
            {
                RequirePlayer(session);
                var sent = player.Chat.Record(player.Uid, ServerConsoleUid, consoleData); player.Save();
                session.Send(CmdIds.SendMsgScRsp, new SendMsgScRsp { EndTime = sent.SentTime }); player.Chat.Notify(sent);
            }
            var result = consoleData.MessageType == MsgType.CustomText && CommandContext.HasPrefix(text)
                ? Execute(session, text) : GmCommandResult.Failure("输入 /help 查看可用命令。");
            Echo(session, result);
            return;
        }
        if (request.ChatData is { } chatData && request.ToUidList.Count > 0)
        {
            foreach (uint uid in request.ToUidList.Distinct())
            {
                var target = Ellen.Database.GameDatabase.Instance.GetLoadedPlayers().FirstOrDefault(item => item.Uid == uid && item.Session is { IsClosed: false, IsLoggedIn: true });
                if (target is null || target == player) throw new PlayerActionException(1, "聊天目标不在线。");
                lock (player.SyncRoot)
                {
                    RequirePlayer(session);
                    var sent = player.Chat.Record(player.Uid, target.Uid, chatData); player.Save();
                    session.Send(CmdIds.SendMsgScRsp, new SendMsgScRsp { EndTime = sent.SentTime }); player.Chat.Notify(sent);
                }
                lock (target.SyncRoot)
                {
                    var received = target.Chat.Record(player.Uid, target.Uid, chatData); target.Save(); target.Chat.Notify(received);
                }
            }
        }
    }
    public static void OnGetLoginChatInfoCsReq(GatewaySession session, byte[] bytes)
    {
        GetLoginChatInfoCsReq.Parser.ParseFrom(bytes); GetLoginChatInfoScRsp result = new();
        result.ContactIdList.Add(session.Player!.Chat.Contacts); session.Send(CmdIds.GetLoginChatInfoScRsp, result);
    }
    public static void OnGetChatFriendHistoryCsReq(GatewaySession session, byte[] bytes)
    {
        GetChatFriendHistoryCsReq.Parser.ParseFrom(bytes); GetChatFriendHistoryScRsp result = new();
        result.FriendHistoryInfo.Add(session.Player!.Chat.RecentContacts()); session.Send(CmdIds.GetChatFriendHistoryScRsp, result);
    }
    public static void OnGetPrivateChatHistoryCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetPrivateChatHistoryCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        if (request.CurrentPlayerUid != 0 && request.CurrentPlayerUid != player.Uid) throw new PlayerActionException(1, "只能读取自己的聊天记录。");
        GetPrivateChatHistoryScRsp result = new() { CurrentPlayerUid = request.CurrentPlayerUid, TargetPlayerUid = request.TargetPlayerUid };
        result.ChatMessageList.Add(player.Chat.GetHistory(request.TargetPlayerUid)); session.Send(CmdIds.GetPrivateChatHistoryScRsp, result);
    }
}
