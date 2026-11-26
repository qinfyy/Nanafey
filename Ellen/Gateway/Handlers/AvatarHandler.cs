using Ellen.Proto;
using Google.Protobuf;

namespace Ellen.Gateway.Handlers;

public static class AvatarHandler
{
    public static void OnSetAvatarEnhancedIdCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetAvatarEnhancedIdCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.SetEnhancedId(request.AvatarId, request.EnhancedId);
        player.Save(); player.Sync();
        session.Send(CmdIds.SetAvatarEnhancedIdScRsp, new SetAvatarEnhancedIdScRsp
        {
            ConfirmTargetAvatarId = request.AvatarId,
            ChosenEnhancedSkillId = request.EnhancedId
        });
    }
    public static void OnGetAvatarDataCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetAvatarDataCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        GetAvatarDataScRsp result = new() { IsGetAll = request.IsGetAll, PlayerOutfitData = new PlayerOutfitData() };
        result.PlayerOutfitData.OutfitList.Add(0);
        var ids = request.IsGetAll ? player.Characters.BaseAvatars.Select(avatar => avatar.AvatarId) : request.BaseAvatarIdList.Select(player.Characters.BaseId).Distinct();
        var selected = ids.ToHashSet();
        foreach (uint id in selected.Order()) result.AvatarList.Add(player.Characters.Basic(player.Characters.Progression(id)));
        foreach (var avatar in player.SaveData.Avatars.Values.Where(avatar => selected.Contains(player.Characters.BaseId(avatar.AvatarId))).OrderBy(avatar => avatar.AvatarId))
            result.AvatarDetailInfo.Add(player.Characters.Detail(avatar));
        result.BasicTypeIdList.Add(player.Characters.UnlockedPaths);
        result.SkinList.Add(player.Inventory.Unlocks.Owned(Ellen.Resources.Rows.ItemSubType.AvatarSkin));
        session.Send(CmdIds.GetAvatarDataScRsp, result);
    }
    public static void OnAvatarExpUpCsReq(GatewaySession session, byte[] bytes)
    {
        var request = AvatarExpUpCsReq.Parser.ParseFrom(bytes); AvatarExpUpScRsp result = new();
        result.ReturnItemList.Add(session.Player!.Characters.ExpUp(request.BaseAvatarId, request.ItemCostList)); var packet = result; session.Player!.Save(); session.Send(CmdIds.AvatarExpUpScRsp, packet);
    }
    public static void OnPromoteAvatarCsReq(GatewaySession session, byte[] bytes)
    {
        var request = PromoteAvatarCsReq.Parser.ParseFrom(bytes); session.Player!.Characters.Promote(request.BaseAvatarId, request.ItemList); var packet = new PromoteAvatarScRsp(); session.Player!.Save(); session.Send(CmdIds.PromoteAvatarScRsp, packet);
    }
    public static void OnRankUpAvatarCsReq(GatewaySession session, byte[] bytes)
    {
        var request = RankUpAvatarCsReq.Parser.ParseFrom(bytes); session.Player!.Characters.RankUp(request.AvatarId, request.Rank, request.CostData); var packet = new RankUpAvatarScRsp(); session.Player!.Save(); session.Send(CmdIds.RankUpAvatarScRsp, packet);
    }
    public static void OnUnlockSkilltreeCsReq(GatewaySession session, byte[] bytes)
    {
        var request = UnlockSkilltreeCsReq.Parser.ParseFrom(bytes); session.Player!.Characters.UnlockSkill(request.PointId, request.Level, request.ItemList);
        var packet = new UnlockSkilltreeScRsp { PointId = request.PointId, Level = request.Level }; session.Player!.Save(); session.Send(CmdIds.UnlockSkilltreeScRsp, packet);
    }
    public static void OnDressAvatarCsReq(GatewaySession session, byte[] bytes)
    {
        var request = DressAvatarCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.Dress(request.AvatarId, request.EquipmentUniqueId); player.Save(); player.Sync(); session.Send(CmdIds.DressAvatarScRsp, new DressAvatarScRsp());
    }
    public static void OnTakeOffEquipmentCsReq(GatewaySession session, byte[] bytes)
    {
        var request = TakeOffEquipmentCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.TakeOff(request.AvatarId); player.Save(); player.Sync(); session.Send(CmdIds.TakeOffEquipmentScRsp, new TakeOffEquipmentScRsp());
    }
    public static void OnTakePromotionRewardCsReq(GatewaySession session, byte[] bytes)
    {
        var request = TakePromotionRewardCsReq.Parser.ParseFrom(bytes);
        var packet = new TakePromotionRewardScRsp { RewardList = session.Player!.Characters.TakePromotionReward(request.BaseAvatarId, request.Promotion) }; session.Player!.Save(); session.Send(CmdIds.TakePromotionRewardScRsp, packet);
    }
    public static void OnSetAvatarPathCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetAvatarPathCsReq.Parser.ParseFrom(bytes); session.Player!.Characters.SetPaths([(uint)request.AvatarId]);
        session.Send(CmdIds.SetAvatarPathScRsp, new SetAvatarPathScRsp { AvatarId = request.AvatarId });
    }
    public static void OnSetMultipleAvatarPathsCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SetMultipleAvatarPathsCsReq.Parser.ParseFrom(bytes); session.Player!.Characters.SetPaths(request.AvatarIdList.Select(id => (uint)id));
        session.Send(CmdIds.SetMultipleAvatarPathsScRsp, new SetMultipleAvatarPathsScRsp());
    }
    public static void OnUnlockAvatarPathCsReq(GatewaySession session, byte[] bytes)
    {
        var request = UnlockAvatarPathCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.UnlockPath((uint)request.AvatarId); player.Save(); player.Sync();
        UnlockAvatarPathScRsp result = new() { AvatarId = request.AvatarId, Reward = new ItemList() };
        result.BasicTypeIdList.Add(player.Characters.UnlockedPaths); session.Send(CmdIds.UnlockAvatarPathScRsp, result);
    }
    public static void OnDressAvatarSkinCsReq(GatewaySession session, byte[] bytes)
    {
        var request = DressAvatarSkinCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.DressSkin(request.AvatarId, request.SkinId); player.Save(); player.Sync();
        session.Send(CmdIds.DressAvatarSkinScRsp, new DressAvatarSkinScRsp());
    }
    public static void OnTakeOffAvatarSkinCsReq(GatewaySession session, byte[] bytes)
    {
        var request = TakeOffAvatarSkinCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.DressSkin(request.AvatarId, 0); player.Save(); player.Sync();
        session.Send(CmdIds.TakeOffAvatarSkinScRsp, new TakeOffAvatarSkinScRsp());
    }
    public static void OnMarkAvatarCsReq(GatewaySession session, byte[] bytes)
    {
        var request = MarkAvatarCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Characters.Mark(request.AvatarId, request.IsMarked); player.Save(); player.Sync();
        session.Send(CmdIds.MarkAvatarScRsp, new MarkAvatarScRsp { AvatarId = request.AvatarId, IsMarked = request.IsMarked });
    }
}
