using Ellen.Database;
using Ellen.Game;
using Ellen.Gateway.Handlers;
using Ellen.Proto;
using Google.Protobuf;
using Serilog;

namespace Ellen.Gateway;

public static class GatewayRouter
{
    private static readonly Dictionary<ushort, (Action<GatewaySession, byte[]> Handle, bool Login)> Handlers = [];
    static GatewayRouter()
    {
        Register(CmdIds.PlayerGetTokenCsReq, AccountHandler.OnPlayerGetTokenCsReq, requiresLogin: false);
        Register(CmdIds.PlayerLoginCsReq, AccountHandler.OnPlayerLoginCsReq, requiresLogin: false);
        Register(CmdIds.PlayerLoginFinishCsReq, AccountHandler.OnPlayerLoginFinishCsReq);
        Register(CmdIds.PlayerHeartBeatCsReq, AccountHandler.OnPlayerHeartBeatCsReq, requiresLogin: false);
        Register(CmdIds.GetBasicInfoCsReq, PlayerHandler.OnGetBasicInfoCsReq);
        Register(CmdIds.GetPlayerBoardDataCsReq, PlayerHandler.OnGetPlayerBoardDataCsReq);
        Register(CmdIds.GetPhoneDataCsReq, PlayerHandler.OnGetPhoneDataCsReq);
        Register(CmdIds.SelectChatBubbleCsReq, PlayerHandler.OnSelectChatBubbleCsReq);
        Register(CmdIds.SelectPhoneThemeCsReq, PlayerHandler.OnSelectPhoneThemeCsReq);
        Register(CmdIds.SetHeadIconCsReq, PlayerHandler.OnSetHeadIconCsReq);
        Register(CmdIds.SetPersonalCardCsReq, PlayerHandler.OnSetPersonalCardCsReq);
        Register(CmdIds.SetNicknameCsReq, PlayerHandler.OnSetNicknameCsReq);
        // GM 可指定其他玩家，入口自行认证，避免持有发送者锁再等待目标玩家锁。
        Register(CmdIds.SetSignatureCsReq, PlayerHandler.OnSetSignatureCsReq, requiresLogin: false);
        Register(CmdIds.GmTalkCsReq, GameMasterHandler.OnGmTalkCsReq, requiresLogin: false);
        Register(CmdIds.SendMsgCsReq, GameMasterHandler.OnSendMsgCsReq, requiresLogin: false);
        Register(CmdIds.GetLoginChatInfoCsReq, GameMasterHandler.OnGetLoginChatInfoCsReq);
        Register(CmdIds.GetChatFriendHistoryCsReq, GameMasterHandler.OnGetChatFriendHistoryCsReq);
        Register(CmdIds.GetPrivateChatHistoryCsReq, GameMasterHandler.OnGetPrivateChatHistoryCsReq);
        Register(CmdIds.GetFriendListInfoCsReq, FriendHandler.OnGetFriendListInfoCsReq, requiresLogin: false);
        Register(CmdIds.GetFriendApplyListInfoCsReq, FriendHandler.OnGetFriendApplyListInfoCsReq, requiresLogin: false);
        Register(CmdIds.GetFriendRecommendListInfoCsReq, FriendHandler.OnGetFriendRecommendListInfoCsReq, requiresLogin: false);
        Register(CmdIds.ApplyFriendCsReq, FriendHandler.OnApplyFriendCsReq, requiresLogin: false);
        Register(CmdIds.HandleFriendCsReq, FriendHandler.OnHandleFriendCsReq, requiresLogin: false);
        Register(CmdIds.DeleteFriendCsReq, FriendHandler.OnDeleteFriendCsReq, requiresLogin: false);
        Register(CmdIds.SetGenderCsReq, PlayerHandler.OnSetGenderCsReq);
        Register(CmdIds.SetPlayerInfoCsReq, PlayerHandler.OnSetPlayerInfoCsReq);
        Register(CmdIds.SetLanguageCsReq, PlayerHandler.OnSetLanguageCsReq);
        Register(CmdIds.GetLevelRewardCsReq, PlayerHandler.OnGetLevelRewardCsReq);
        Register(CmdIds.GetLevelRewardTakenListCsReq, PlayerHandler.OnGetLevelRewardTakenListCsReq);
        Register(CmdIds.GetBagCsReq, InventoryHandler.OnGetBagCsReq);
        Register(CmdIds.UseItemCsReq, InventoryHandler.OnUseItemCsReq);
        Register(CmdIds.ExpUpEquipmentCsReq, InventoryHandler.OnExpUpEquipmentCsReq);
        Register(CmdIds.PromoteEquipmentCsReq, InventoryHandler.OnPromoteEquipmentCsReq);
        Register(CmdIds.RankUpEquipmentCsReq, InventoryHandler.OnRankUpEquipmentCsReq);
        Register(CmdIds.LockEquipmentCsReq, InventoryHandler.OnLockEquipmentCsReq);
        Register(CmdIds.ExpUpRelicCsReq, InventoryHandler.OnExpUpRelicCsReq);
        Register(CmdIds.DressRelicAvatarCsReq, InventoryHandler.OnDressRelicAvatarCsReq);
        Register(CmdIds.TakeOffRelicCsReq, InventoryHandler.OnTakeOffRelicCsReq);
        Register(CmdIds.LockRelicCsReq, InventoryHandler.OnLockRelicCsReq);
        Register(CmdIds.DiscardRelicCsReq, InventoryHandler.OnDiscardRelicCsReq);
        Register(CmdIds.RelicReforgeCsReq, InventoryHandler.OnRelicReforgeCsReq);
        Register(CmdIds.RelicReforgeConfirmCsReq, InventoryHandler.OnRelicReforgeConfirmCsReq);
        Register(CmdIds.ComposeItemCsReq, InventoryHandler.OnComposeItemCsReq);
        Register(CmdIds.ComposeSelectedRelicCsReq, InventoryHandler.OnComposeSelectedRelicCsReq);
        Register(CmdIds.SellItemCsReq, InventoryHandler.OnSellItemCsReq);
        Register(CmdIds.DestroyItemCsReq, InventoryHandler.OnDestroyItemCsReq);
        Register(CmdIds.GetAvatarDataCsReq, AvatarHandler.OnGetAvatarDataCsReq);
        Register(CmdIds.SetAvatarEnhancedIdCsReq, AvatarHandler.OnSetAvatarEnhancedIdCsReq);
        Register(CmdIds.AvatarExpUpCsReq, AvatarHandler.OnAvatarExpUpCsReq);
        Register(CmdIds.PromoteAvatarCsReq, AvatarHandler.OnPromoteAvatarCsReq);
        Register(CmdIds.RankUpAvatarCsReq, AvatarHandler.OnRankUpAvatarCsReq);
        Register(CmdIds.UnlockSkilltreeCsReq, AvatarHandler.OnUnlockSkilltreeCsReq);
        Register(CmdIds.DressAvatarCsReq, AvatarHandler.OnDressAvatarCsReq);
        Register(CmdIds.TakeOffEquipmentCsReq, AvatarHandler.OnTakeOffEquipmentCsReq);
        Register(CmdIds.TakePromotionRewardCsReq, AvatarHandler.OnTakePromotionRewardCsReq);
        Register(CmdIds.SetAvatarPathCsReq, AvatarHandler.OnSetAvatarPathCsReq);
        Register(CmdIds.SetMultipleAvatarPathsCsReq, AvatarHandler.OnSetMultipleAvatarPathsCsReq);
        Register(CmdIds.UnlockAvatarPathCsReq, AvatarHandler.OnUnlockAvatarPathCsReq);
        Register(CmdIds.DressAvatarSkinCsReq, AvatarHandler.OnDressAvatarSkinCsReq);
        Register(CmdIds.TakeOffAvatarSkinCsReq, AvatarHandler.OnTakeOffAvatarSkinCsReq);
        Register(CmdIds.MarkAvatarCsReq, AvatarHandler.OnMarkAvatarCsReq);
        Register(CmdIds.GetAllLineupDataCsReq, LineupHandler.OnGetAllLineupDataCsReq);
        Register(CmdIds.GetCurLineupDataCsReq, LineupHandler.OnGetCurLineupDataCsReq);
        Register(CmdIds.JoinLineupCsReq, LineupHandler.OnJoinLineupCsReq);
        Register(CmdIds.ReplaceLineupCsReq, LineupHandler.OnReplaceLineupCsReq);
        Register(CmdIds.QuitLineupCsReq, LineupHandler.OnQuitLineupCsReq);
        Register(CmdIds.SwapLineupCsReq, LineupHandler.OnSwapLineupCsReq);
        Register(CmdIds.SwitchLineupIndexCsReq, LineupHandler.OnSwitchLineupIndexCsReq);
        Register(CmdIds.ChangeLineupLeaderCsReq, LineupHandler.OnChangeLineupLeaderCsReq);
        Register(CmdIds.SetLineupNameCsReq, LineupHandler.OnSetLineupNameCsReq);
        Register(CmdIds.GetCurSceneInfoCsReq, SceneHandler.OnGetCurSceneInfoCsReq);
        Register(CmdIds.EnterSceneCsReq, SceneHandler.OnEnterSceneCsReq);
        Register(CmdIds.SceneEntityMoveCsReq, SceneHandler.OnSceneEntityMoveCsReq);
        Register(CmdIds.SceneEntityTeleportCsReq, SceneHandler.OnSceneEntityTeleportCsReq);
        Register(CmdIds.InteractPropCsReq, SceneHandler.OnInteractPropCsReq);
        Register(CmdIds.GetEnteredSceneCsReq, SceneHandler.OnGetEnteredSceneCsReq);
        Register(CmdIds.GetUnlockTeleportCsReq, SceneHandler.OnGetUnlockTeleportCsReq);
        Register(CmdIds.GetSceneMapInfoCsReq, SceneHandler.OnGetSceneMapInfoCsReq);
        Register(CmdIds.GetMissionDataCsReq, MissionHandler.OnGetMissionDataCsReq);
        Register(CmdIds.GetMissionStatusCsReq, MissionHandler.OnGetMissionStatusCsReq);
        Register(CmdIds.GetTutorialCsReq, MissionHandler.OnGetTutorialCsReq);
        Register(CmdIds.UnlockTutorialCsReq, MissionHandler.OnUnlockTutorialCsReq);
        Register(CmdIds.FinishTutorialCsReq, MissionHandler.OnFinishTutorialCsReq);
        Register(CmdIds.GetTutorialGuideCsReq, MissionHandler.OnGetTutorialGuideCsReq);
        Register(CmdIds.UnlockTutorialGuideCsReq, MissionHandler.OnUnlockTutorialGuideCsReq);
        Register(CmdIds.FinishTutorialGuideCsReq, MissionHandler.OnFinishTutorialGuideCsReq);
        Register(CmdIds.ContentPackageGetDataCsReq, MissionHandler.OnContentPackageGetDataCsReq);
        Register(CmdIds.GetMainMissionCustomValueCsReq, MissionHandler.OnGetMainMissionCustomValueCsReq);
        Register(CmdIds.SyncClientResVersionCsReq, AccountHandler.OnSyncClientResVersionCsReq);
        Register(CmdIds.GetArchiveDataCsReq, PlayerHandler.OnGetArchiveDataCsReq);
        Register(CmdIds.GetCurBattleInfoCsReq, SceneHandler.OnGetCurBattleInfoCsReq);
        Register(CmdIds.GetBigDataRecommendCsReq, RecommendHandler.OnGetBigDataRecommendCsReq);
        Register(CmdIds.GetBigDataAllRecommendCsReq, RecommendHandler.OnGetBigDataAllRecommendCsReq);
    }
    private static void Register(CmdIds request, Action<GatewaySession, byte[]> handle, bool requiresLogin = true)
        => Handlers.Add((ushort)request, (handle, requiresLogin));
    public static bool CanHandle(ushort id) => Handlers.ContainsKey(id) || ProtoFallbackHandler.CanReply(id);
    public static void Dispatch(GatewaySession session, ushort id, byte[] body)
    {
        if (session.IsClosed) return;
        try
        {
            if (!Handlers.TryGetValue(id, out var endpoint))
            {
                if (ProtoFallbackHandler.TryEmpty(id, out var responseId, out var response)) session.Send(responseId, response!);
                return;
            }
            if (!endpoint.Login)
            {
                endpoint.Handle(session, body);
                return;
            }
            var player = session.Player ?? throw new PlayerActionException(1, "会话尚未认证。");
            lock (player.SyncRoot)
            {
                if (session.IsClosed) return;
                if (!session.IsLoggedIn || !ReferenceEquals(player.Session, session)) throw new PlayerActionException(1, "会话未登录或已被替换。");
                endpoint.Handle(session, body);
                player.Sync();
            }
        }
        catch (PlayerActionException exception) { Error(session, id, (uint)Math.Max(1, exception.Retcode), exception.Message); }
        catch (AccountIdentityException) { Error(session, id, 1, "账号或令牌无效"); }
        catch (InvalidProtocolBufferException) { Error(session, id, 1, "Protobuf 请求无效"); }
        catch (OverflowException) { Error(session, id, 1, "请求数值越界"); }
        catch (Exception exception) { Log.Error(exception, "处理数据包 {Command} 失败", (CmdIds)id); session.Close(2); }
    }
    private static void Error(GatewaySession session, ushort id, uint code, string reason)
    {
        if (session.IsClosed) return;
        if (!ProtoFallbackHandler.TryError(id, code, out var responseId, out var message))
        {
            Log.Debug("忽略星铁命令 {Command} ({CommandId})：{Reason}，没有对应错误应答，保持连接", (CmdIds)id, id, reason);
            return;
        }
        try { session.Send(responseId, message!); }
        catch (Exception exception) { Log.Debug(exception, "会话 {Conv} 的错误应答发送失败", session.Conv); session.Close(2); }
        Log.Warning("拒绝星铁命令 {Command}：{Reason}", (CmdIds)id, reason);
    }
}
