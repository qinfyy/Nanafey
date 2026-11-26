using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.GameMaster.Commands;

public static class GiveCommand
{
    public static void Execute(CommandContext context)
    {
        if (context.Args.Count == 0) throw new GameMasterCommandException("用法：give [@UID] 物品ID... [x数量 lv等级 r星魂或叠影 p突破 s行迹]。");
        var items = context.Args.Select(value => (Id: CommandContext.Number(value), Count: context.Amount ?? 1)).ToArray();
        if (items.Select(item => item.Id).Distinct().Count() != items.Length) throw new GameMasterCommandException("同一物品请使用 x数量，不要重复填写 ID。");
        Grant(context, items);
    }
    internal static void Grant(CommandContext context, IReadOnlyCollection<(uint Id, uint Count)> items)
    {
        var player = context.Target; var catalog = GameTableCatalog.Instance;
        ulong cones = 0, relics = 0;
        foreach (var (id, count) in items)
        {
            var row = catalog.GetTable<ItemConfigExcel>().GetData(id);
            if (row.ItemMainType == ItemMainType.AvatarCard)
            {
                if (count != 1) throw new GameMasterCommandException("角色不接受 x数量，星魂使用 r0 至 r6。");
                player.Characters.ValidateProperties(id, context.Level, context.Rank, context.Promotion, context.Stage);
            }
            else
            {
                bool relic = row.ItemMainType == ItemMainType.Relic;
                player.Inventory.ValidateGrant(id, count, context.Level ?? (relic ? 0u : 1u), context.Rank ?? 1, context.Promotion);
                if (row.ItemMainType == ItemMainType.Equipment) cones += count;
                if (relic) relics += count;
            }
        }
        if (cones + (ulong)player.SaveData.Inventory.Equipment.Count > 1500 || relics + (ulong)player.SaveData.Inventory.Relics.Count > 2000)
            throw new GameMasterCommandException("背包容量不足，光锥上限 1500，遗器上限 2000。");
        if ((ulong)player.SaveData.Inventory.NextUniqueId + cones + relics > uint.MaxValue) throw new GameMasterCommandException("物品实例编号已用尽。");
        foreach (var (id, count) in items)
        {
            var row = catalog.GetTable<ItemConfigExcel>().GetData(id);
            if (row.ItemMainType == ItemMainType.AvatarCard) player.Characters.Grant(id, context.Level, context.Rank, context.Promotion, context.Stage);
            else player.Inventory.Grant(id, count, context.Level ?? (row.ItemMainType == ItemMainType.Relic ? 0u : 1u), context.Rank ?? 1, context.Promotion);
        }
        player.Save(); player.Sync();
        foreach (var (id, _) in items) player.Inventory.Unlocks.Notify(id);
        context.SendMessage($"已给予玩家 {player.Uid} {items.Count} 种物品或角色。");
    }
}
