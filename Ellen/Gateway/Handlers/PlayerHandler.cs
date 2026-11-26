using Ellen.Proto;
using Ellen.GameMaster;
using Google.Protobuf;

namespace Ellen.Gateway.Handlers;

public static class PlayerHandler
{
    public static void OnGetBasicInfoCsReq(GatewaySession session, byte[] bytes)
    {
        GetBasicInfoCsReq.Parser.ParseFrom(bytes); var player = session.Player!; player.Profile.RecoverStamina(); var profile = player.SaveData.Profile;
        session.Send(CmdIds.GetBasicInfoScRsp, new GetBasicInfoScRsp { Gender = profile.Gender, IsGenderSet = profile.Gender != 0, GameplayBirthday = profile.Birthday, CurDay = 1,
            LastSetNicknameTime = profile.LastNicknameChange, NextRecoverTime = profile.LastStaminaRecover + 360, PlayerSettingInfo = new PlayerSettingInfo() });
    }
    public static void OnGetPlayerBoardDataCsReq(GatewaySession session, byte[] bytes)
    {
        GetPlayerBoardDataCsReq.Parser.ParseFrom(bytes); var data = session.Player!.SaveData.Profile;
        GetPlayerBoardDataScRsp response = new() { Signature = data.Signature, CurrentHeadIconId = data.HeadIcon };
        response.CurrentPersonalCard = data.PersonalCard;
        response.UnlockedPersonalCardList.Add(session.Player!.Inventory.Unlocks.Owned(Ellen.Resources.Rows.ItemSubType.PersonalCard));
        response.UnlockedHeadIconList.Add(session.Player.Inventory.Unlocks.Board().UnlockedHeadIconList); session.Send(CmdIds.GetPlayerBoardDataScRsp, response);
    }
    public static void OnGetPhoneDataCsReq(GatewaySession session, byte[] bytes)
    {
        GetPhoneDataCsReq.Parser.ParseFrom(bytes); session.Send(CmdIds.GetPhoneDataScRsp, session.Player!.Inventory.Unlocks.Phone());
    }
    public static void OnSelectChatBubbleCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SelectChatBubbleCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.Unlocks.Select(Ellen.Resources.Rows.ItemSubType.ChatBubble, request.BubbleId); player.Save();
        session.Send(CmdIds.SelectChatBubbleScRsp, new SelectChatBubbleScRsp { BubbleId = request.BubbleId, CurChatBubble = request.BubbleId });
    }
    public static void OnSelectPhoneThemeCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SelectPhoneThemeCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.Unlocks.Select(Ellen.Resources.Rows.ItemSubType.PhoneTheme, request.ThemeId); player.Save();
        session.Send(CmdIds.SelectPhoneThemeScRsp, new SelectPhoneThemeScRsp { ThemeId = request.ThemeId, CurPhoneTheme = request.ThemeId });
    }
    public static void OnSetHeadIconCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetHeadIconCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.Unlocks.Select(Ellen.Resources.Rows.ItemSubType.HeadIcon, request.Id); player.Save();
        session.Send(CmdIds.SetHeadIconScRsp, new SetHeadIconScRsp { CurrentHeadIconId = request.Id });
    }
    public static void OnSetPersonalCardCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetPersonalCardCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.Unlocks.Select(Ellen.Resources.Rows.ItemSubType.PersonalCard, request.Id); player.Save();
        session.Send(CmdIds.SetPersonalCardScRsp, new SetPersonalCardScRsp { CurrentPersonalCard = request.Id });
    }
    public static void OnSetNicknameCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetNicknameCsReq.Parser.ParseFrom(bytes); session.Player!.Profile.SetNickname(request.Nickname);
        var packet = new SetNicknameScRsp { IsModify = request.IsModify, ModifiedTime = session.Player.SaveData.Profile.LastNicknameChange }; session.Player!.Save(); session.Send(CmdIds.SetNicknameScRsp, packet);
    }
    public static void OnSetSignatureCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetSignatureCsReq.Parser.ParseFrom(bytes); var player = GameMasterHandler.RequirePlayer(session);
        if (CommandContext.HasPrefix(request.Signature.Trim()))
        {
            var result = GameMasterHandler.Execute(session, request.Signature);
            lock (player.SyncRoot)
            {
                GameMasterHandler.RequirePlayer(session);
                session.Send(CmdIds.SetSignatureScRsp, new SetSignatureScRsp { Signature = player.SaveData.Profile.Signature });
                GameMasterHandler.Echo(session, result);
            }
            return;
        }
        lock (player.SyncRoot)
        {
            GameMasterHandler.RequirePlayer(session); player.Profile.SetSignature(request.Signature); player.Save();
            session.Send(CmdIds.SetSignatureScRsp, new SetSignatureScRsp { Signature = player.SaveData.Profile.Signature }); player.Sync();
        }
    }
    public static void OnSetGenderCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetGenderCsReq.Parser.ParseFrom(bytes); session.Player!.Profile.SetGender((uint)request.Gender);
        var packet = new SetGenderScRsp { MultiPathAvatarType = (MultiPathAvatarType)(request.Gender == (Gender)1 ? 8001 : 8002) }; session.Player!.Save(); session.Send(CmdIds.SetGenderScRsp, packet);
    }
    public static void OnSetPlayerInfoCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetPlayerInfoCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Profile.SetNickname(request.Nickname); player.Profile.SetGender((uint)request.Gender);
        var packet = new SetPlayerInfoScRsp { IsModify = request.IsModify, ModifiedTime = player.SaveData.Profile.LastNicknameChange,
            MultiPathAvatarType = (MultiPathAvatarType)(request.Gender == (Gender)1 ? 8001 : 8002) }; session.Player!.Save(); session.Send(CmdIds.SetPlayerInfoScRsp, packet);
    }
    public static void OnSetLanguageCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetLanguageCsReq.Parser.ParseFrom(bytes); session.Player!.Profile.SetLanguage((uint)request.LanguageType); var packet = new SetLanguageScRsp(); session.Player!.Save(); session.Send(CmdIds.SetLanguageScRsp, packet);
    }
    public static void OnGetLevelRewardCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetLevelRewardCsReq.Parser.ParseFrom(bytes);
        var packet = new GetLevelRewardScRsp { Level = request.Level, Reward = session.Player!.Profile.TakeLevelReward(request.Level) }; session.Player!.Save(); session.Send(CmdIds.GetLevelRewardScRsp, packet);
    }
    public static void OnGetLevelRewardTakenListCsReq(GatewaySession session, byte[] bytes)
    {
        GetLevelRewardTakenListCsReq.Parser.ParseFrom(bytes); GetLevelRewardTakenListScRsp result = new();
        result.LevelRewardTakenIds.Add(session.Player!.SaveData.Profile.TakenLevelRewards); session.Send(CmdIds.GetLevelRewardTakenListScRsp, result);
    }
    public static void OnGetArchiveDataCsReq(GatewaySession session, byte[] bytes)
    {
        GetArchiveDataCsReq.Parser.ParseFrom(bytes);
        ArchiveData archive = new(); var data = session.Player!.SaveData;
        archive.ArchiveAvatarIdList.Add(data.Avatars.Keys.Order());
        archive.ArchiveEquipmentIdList.Add(data.Inventory.Equipment.Values.Select(item => item.ItemId).Distinct().Order());
        session.Send(CmdIds.GetArchiveDataScRsp, new GetArchiveDataScRsp { ArchiveData = archive });
    }
}
