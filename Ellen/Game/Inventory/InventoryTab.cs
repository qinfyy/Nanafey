using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

public enum InventoryTabType { None, Material, Equipment, Relic }

public sealed class InventoryTab(Player player, InventoryTabType type, int capacity)
{
    public InventoryTabType Type => type;
    public int Capacity => capacity;
    public int Count => type switch
    {
        InventoryTabType.Equipment => player.SaveData.Inventory.Equipment.Count,
        InventoryTabType.Relic => player.SaveData.Inventory.Relics.Count,
        InventoryTabType.Material => player.SaveData.Inventory.Items.Count(item => item.Value > 0 &&
            GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetRowById(item.Key) is { } row && ForItem(row.ItemMainType) == type && !player.Inventory.Unlocks.IsUnlock(row)),
        _ => 0
    };
    public int AvailableCapacity => Math.Max(0, Capacity - Count);
    public static InventoryTabType ForItem(ItemMainType type) => type switch
    {
        ItemMainType.Equipment => InventoryTabType.Equipment,
        ItemMainType.Relic => InventoryTabType.Relic,
        ItemMainType.Usable or ItemMainType.Material or ItemMainType.Mission or ItemMainType.Pet => InventoryTabType.Material,
        _ => InventoryTabType.None
    };
}
