using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.GameMaster.Commands;

public static class GiveAllCommand
{
    public static void Execute(CommandContext context)
    {
        if (context.Args.Count != 1) throw new GameMasterCommandException("用法：giveall [@UID] materials|avatars|lightcones|relics|usables|food|skin。");
        var catalog = GameTableCatalog.Instance; var player = context.Target;
        var rows = catalog.GetTable<ItemConfigExcel>().Rows;
        string type = context.Args[0].ToLowerInvariant();
        IEnumerable<ItemRow> selected = type switch
        {
            "m" or "materials" or "mats" => rows.Where(row => row.PurposeType is >= 1 and <= 7 or 10 || row.ItemSubType == ItemSubType.AvatarExRankMaterial),
            "a" or "characters" or "avatars" => rows.Where(row => row.ItemMainType == ItemMainType.AvatarCard && (row.ID < 2000 || row.ID == 8001) &&
                catalog.GetTable<AvatarConfigExcel>().GetRowById(row.ID) is not null),
            "lc" or "lightcones" => rows.Where(row => row.ItemMainType == ItemMainType.Equipment && catalog.GetTable<EquipmentConfigExcel>().GetRowById(row.ID) is not null),
            "r" or "relics" => rows.Where(row => row.ItemMainType == ItemMainType.Relic && row.Rarity == ItemRarity.SuperRare &&
                catalog.GetTable<RelicConfigExcel>().GetRowById(row.ID) is not null),
            "consumables" or "food" => rows.Where(row => row.ItemSubType == ItemSubType.Food),
            "unlocks" or "usables" or "icons" => rows.Where(row => player.Inventory.Unlocks.IsUnlock(row) && row.ItemSubType != ItemSubType.AvatarSkin),
            "skin" or "skins" => rows.Where(row => row.ItemSubType == ItemSubType.AvatarSkin),
            _ => throw new GameMasterCommandException("未知发放类别，使用 help giveall 查看帮助。")
        };
        List<(uint Id, uint Count)> items = [];
        foreach (var row in selected.DistinctBy(row => row.ID).OrderBy(row => row.ID))
        {
            bool unique = row.ItemMainType is ItemMainType.AvatarCard or ItemMainType.Equipment or ItemMainType.Relic || player.Inventory.Unlocks.IsUnlock(row);
            uint count = unique ? 1 : context.Amount ?? (row.ItemSubType == ItemSubType.Food ? 1000u : 10000u);
            if (!unique && row.PileLimit > 0) count = Math.Min(count, row.PileLimit - Math.Min(row.PileLimit, player.Inventory.Count(row.ID)));
            if (count > 0) items.Add((row.ID, count));
        }
        if (type is "m" or "materials" or "mats")
        {
            items.RemoveAll(item => item.Id == 2);
            var credits = catalog.GetTable<ItemConfigExcel>().GetData(2);
            uint count = Math.Min(100000000u, (credits.PileLimit == 0 ? uint.MaxValue : credits.PileLimit) - Math.Min(credits.PileLimit == 0 ? uint.MaxValue : credits.PileLimit, player.Inventory.Count(2)));
            if (count > 0) items.Add((2, count));
        }
        if (type is "a" or "characters" or "avatars")
            foreach (var (id, _) in items.ToArray())
            {
                uint rank = context.Rank ?? player.SaveData.Avatars.GetValueOrDefault(id)?.Rank ?? 0;
                var eidolon = catalog.GetTable<ItemConfigExcel>().GetRowById(id + 10000);
                if (eidolon?.ItemSubType != ItemSubType.Eidolon) continue;
                uint owned = player.Inventory.Count(eidolon.ID), maximum = catalog.GetTable<AvatarConfigExcel>().GetData(id).MaxRank;
                uint needed = maximum - Math.Min(maximum, rank + Math.Min(maximum, owned));
                if (needed > 0) items.Add((eidolon.ID, needed));
            }
        if (items.Count == 0) { context.SendMessage("没有需要发放的物品。"); return; }
        GiveCommand.Grant(context, items);
    }
}
