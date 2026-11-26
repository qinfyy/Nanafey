using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

internal static class InventoryExperience
{
    internal static List<PileItem> RelicRefund(ulong exp) => Refund(exp,
        GameTableCatalog.Instance.GetTable<RelicExpItemExcel>().Rows.Select(row => (row.ItemID, row.ExpProvide)));
    internal static List<PileItem> EquipmentRefund(ulong exp) => Refund(exp,
        GameTableCatalog.Instance.GetTable<EquipmentExpItemConfigExcel>().Rows.Select(row => (row.ItemID, row.ExpProvide)));
    private static List<PileItem> Refund(ulong exp, IEnumerable<(uint Id, uint Exp)> items)
    {
        List<PileItem> result = [];
        foreach (var item in items.Where(item => item.Exp > 0).OrderByDescending(item => item.Exp))
        {
            uint count = checked((uint)(exp / item.Exp)); if (count == 0) continue;
            result.Add(new() { ItemId = item.Id, ItemNum = count }); exp -= (ulong)count * item.Exp;
        }
        return result;
    }
}
