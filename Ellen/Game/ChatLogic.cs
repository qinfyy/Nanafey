using Ellen.Database;
using Ellen.Proto;

namespace Ellen.Game;

public sealed class ChatLogic(Player player) : PlayerLogicBase(player)
{
    public const uint ConsoleUid = 99;
    private const int HistoryLimit = 100;
    private Dictionary<uint, ChatMessageSaveData[]> History => Player.SaveData.ChatHistory;
    public IEnumerable<uint> Contacts => History.Keys.Append(ConsoleUid).Distinct().Order();
    public static void Validate(ChatData? data)
    {
        if (data is null || data.DetailChatMsgInfo is null ||
            data.MessageType == MsgType.CustomText && (string.IsNullOrWhiteSpace(data.DetailChatMsgInfo.Text) || data.DetailChatMsgInfo.Text.Length > 4096) ||
            data.MessageType == MsgType.Emoji && data.DetailChatMsgInfo.Emote == 0 || data.MessageType is not (MsgType.CustomText or MsgType.Emoji))
            throw new PlayerActionException(1, "仅支持有效的私聊文字和表情。");
    }
    public ChatMessageSaveData Record(uint fromUid, uint toUid, ChatData data)
    {
        Player.RequireLock(); Validate(data);
        if (fromUid != Player.Uid && toUid != Player.Uid) throw new InvalidOperationException("聊天消息不属于当前玩家。");
        uint contact = fromUid == Player.Uid ? toUid : fromUid;
        if (!History.ContainsKey(contact) && History.Count >= 100) throw new PlayerActionException(1, "聊天联系人已达到上限。");
        ChatMessageSaveData message = new()
        {
            FromUid = fromUid, ToUid = toUid, SentTime = (ulong)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            MessageType = (uint)data.MessageType, Text = data.DetailChatMsgInfo.Text, Emote = data.DetailChatMsgInfo.Emote
        };
        History[contact] = [.. History.GetValueOrDefault(contact, []).TakeLast(HistoryLimit - 1), message];
        Player.MarkDirty(false); return message;
    }
    public void Notify(ChatMessageSaveData message) => Player.Send(CmdIds.RevcMsgScNotify,
        new RevcMsgScNotify { ChatType = ChatType.Private, ToUid = message.ToUid, Msg = ToProto(message) });
    public IEnumerable<Chat> GetHistory(uint contact)
    {
        Player.RequireLock(); return History.GetValueOrDefault(contact, []).Reverse().Select(ToProto);
    }
    public IEnumerable<FriendHistoryInfo> RecentContacts()
    {
        Player.RequireLock();
        return Contacts.Select(uid => new FriendHistoryInfo { TargetPlayerUid = uid,
            LastSendTime = checked((long)(History.GetValueOrDefault(uid, []).LastOrDefault()?.SentTime ?? 0)) });
    }
    private static Chat ToProto(ChatMessageSaveData message)
    {
        Chat result = new()
        {
            SentTime = message.SentTime,
            ChatIdentifierInfo = new ChatIdentifier { ChatIdentifierType = ChatIdentifierType.Texture, OwnerUid = message.FromUid },
            ChatIdentifier = new ChatIdentifier { ChatIdentifierType = ChatIdentifierType.Texture, OwnerUid = message.ToUid }
        };
        DetailChatMessageInfo detail = message.MessageType == (uint)MsgType.Emoji ? new() { Emote = message.Emote } : new() { Text = message.Text };
        result.ComponentInfo.Add(new ChatData { MessageType = (MsgType)message.MessageType, DetailChatMsgInfo = detail }); return result;
    }
}
