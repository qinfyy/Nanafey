using Ellen.Proto;
using Google.Protobuf;
using Ellen.Game;

namespace Ellen.Gateway.Handlers;

public static class InventoryHandler
{
    public static void OnGetBagCsReq(GatewaySession session, byte[] bytes)
    {
        GetBagCsReq.Parser.ParseFrom(bytes); var inventory = session.Player!.Inventory;
        GetBagScRsp result = new(); result.MaterialList.Add(inventory.Materials()); result.EquipmentList.Add(inventory.Equipment());
        result.RelicList.Add(inventory.Relics.ToProto()); session.Send(CmdIds.GetBagScRsp, result);
    }
    public static void OnUseItemCsReq(GatewaySession session, byte[] bytes)
    {
        var request = UseItemCsReq.Parser.ParseFrom(bytes);
        var packet = new UseItemScRsp { UseItemId = request.UseItemId, UseItemCount = request.UseItemCount,
            ReturnData = session.Player!.Inventory.ItemUse.Use(request.UseItemId, request.UseItemCount, request.OptionalRewardId, request.BaseAvatarId) };
        session.Player!.Save(); session.Send(CmdIds.UseItemScRsp, packet); session.Player.Sync();
    }
    public static void OnExpUpEquipmentCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ExpUpEquipmentCsReq.Parser.ParseFrom(bytes); ExpUpEquipmentScRsp result = new();
        result.ReturnItemList.Add(session.Player!.Inventory.ExpUpEquipment(request.EquipmentUniqueId, request.CostData)); var packet = result; session.Player!.Save(); session.Send(CmdIds.ExpUpEquipmentScRsp, packet);
    }
    public static void OnPromoteEquipmentCsReq(GatewaySession session, byte[] bytes)
    {
        var request = PromoteEquipmentCsReq.Parser.ParseFrom(bytes); session.Player!.Inventory.PromoteEquipment(request.EquipmentUniqueId, request.CostData); var packet = new PromoteEquipmentScRsp(); session.Player!.Save(); session.Send(CmdIds.PromoteEquipmentScRsp, packet);
    }
    public static void OnRankUpEquipmentCsReq(GatewaySession session, byte[] bytes)
    {
        var request = RankUpEquipmentCsReq.Parser.ParseFrom(bytes); session.Player!.Inventory.RankUpEquipment(request.EquipmentUniqueId, request.CostData); var packet = new RankUpEquipmentScRsp(); session.Player!.Save(); session.Send(CmdIds.RankUpEquipmentScRsp, packet);
    }
    public static void OnLockEquipmentCsReq(GatewaySession session, byte[] bytes)
    {
        var request = LockEquipmentCsReq.Parser.ParseFrom(bytes); session.Player!.Inventory.LockEquipment(request.EquipmentIdList, request.IsProtected); var packet = new LockEquipmentScRsp(); session.Player!.Save(); session.Send(CmdIds.LockEquipmentScRsp, packet);
    }
    public static void OnExpUpRelicCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ExpUpRelicCsReq.Parser.ParseFrom(bytes);
        var result = new ExpUpRelicScRsp(); result.ReturnItemList.Add(session.Player!.Inventory.Relics.ExpUp(request.RelicUniqueId, request.CostData));
        session.Send(CmdIds.ExpUpRelicScRsp, result);
    }
    public static void OnDressRelicAvatarCsReq(GatewaySession session, byte[] bytes)
    {
        var request = DressRelicAvatarCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.EquipRelic(request.AvatarId, request.SwitchList); player.Save();
        session.Send(CmdIds.DressRelicAvatarScRsp, new DressRelicAvatarScRsp { AvatarId = request.AvatarId }); player.Sync();
    }
    public static void OnTakeOffRelicCsReq(GatewaySession session, byte[] bytes)
    {
        var request = TakeOffRelicCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.UnequipRelic(request.AvatarId, request.SlotList); player.Save(); session.Send(CmdIds.TakeOffRelicScRsp, new TakeOffRelicScRsp()); player.Sync();
    }
    public static void OnLockRelicCsReq(GatewaySession session, byte[] bytes)
    {
        var request = LockRelicCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.LockRelics(request.RelicIdList, request.IsProtected); player.Save(); session.Send(CmdIds.LockRelicScRsp, new LockRelicScRsp()); player.Sync();
    }
    public static void OnDiscardRelicCsReq(GatewaySession session, byte[] bytes)
    {
        var request = DiscardRelicCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        if (!Enum.IsDefined(request.RelicDiscardType)) throw new PlayerActionException(1, "遗器弃置类型无效。");
        player.Inventory.DiscardRelics(request.RelicIdList, request.IsDiscard); player.Save();
        DiscardRelicScRsp response = new() { RelicDiscardType = request.RelicDiscardType, IsDiscard = request.IsDiscard };
        response.RelicIdList.Add(request.RelicIdList); session.Send(CmdIds.DiscardRelicScRsp, response); player.Sync();
    }
    public static void OnRelicReforgeCsReq(GatewaySession session, byte[] bytes)
    {
        var request = RelicReforgeCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.ReforgeRelic(request.RelicUniqueId, request.RelicSubstatBlocked); player.Save();
        session.Send(CmdIds.RelicReforgeScRsp, new RelicReforgeScRsp()); player.Sync();
    }
    public static void OnRelicReforgeConfirmCsReq(GatewaySession session, byte[] bytes)
    {
        var request = RelicReforgeConfirmCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.ConfirmReforgeRelic(request.RelicUniqueId, request.UseOldRelic); player.Save();
        session.Send(CmdIds.RelicReforgeConfirmScRsp, new RelicReforgeConfirmScRsp()); player.Sync();
    }
    public static void OnComposeItemCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ComposeItemCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        var rewards = player.Inventory.Exchange.Compose(request); player.Save();
        session.Send(CmdIds.ComposeItemScRsp, new ComposeItemScRsp { ComposeId = request.ComposeId, Count = request.Count, ReturnItemList = rewards }); player.Sync();
    }
    public static void OnComposeSelectedRelicCsReq(GatewaySession session, byte[] bytes)
    {
        var request = ComposeSelectedRelicCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        var rewards = player.Inventory.Exchange.ComposeRelic(request); player.Save();
        session.Send(CmdIds.ComposeSelectedRelicScRsp, new ComposeSelectedRelicScRsp { ComposeId = request.ComposeId, ReturnItemList = rewards }); player.Sync();
    }
    public static void OnSellItemCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SellItemCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        ItemList rewards = player.Inventory.Exchange.Sell(request.CostData, request.ToMaterial); player.Save();
        session.Send(CmdIds.SellItemScRsp, new SellItemScRsp { ReturnItemList = rewards }); player.Sync();
    }
    public static void OnDestroyItemCsReq(GatewaySession session, byte[] bytes)
    {
        var request = DestroyItemCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Inventory.Exchange.Destroy(request.ItemId, request.ItemCount); player.Save();
        session.Send(CmdIds.DestroyItemScRsp, new DestroyItemScRsp { ADOIMNBAGKC = request.ADOIMNBAGKC }); player.Sync();
    }
}
