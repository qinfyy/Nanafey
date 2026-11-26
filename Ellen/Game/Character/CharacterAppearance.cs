using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game;

public sealed partial class CharacterLogic
{
    public void Mark(uint id, bool marked) { Player.RequireLock(); Progression(id).Marked = marked; Player.MarkDirty(); }
    public void DressSkin(uint id, uint skinId)
    {
        Player.RequireLock(); var avatar = Equippable(id);
        if (skinId != 0)
        {
            var skin = GameTableCatalog.Instance.GetTable<AvatarSkinExcel>().GetRowById(skinId);
            if (skin is null || skin.AvatarID != avatar.AvatarId || !Player.Inventory.Unlocks.Owned(ItemSubType.AvatarSkin).Contains(skinId))
                throw new PlayerActionException(1, "未拥有该角色的服装。");
        }
        avatar.SkinId = skinId; Player.MarkDirty();
    }
}
