// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GridFightBonusType : int
{
    Gold = 0,
    Refresh = 2,
    SpecificAvatar = 5,
    RandomAvatar = 6,
    Item = 7,
    Exp = 8,
    Orb = 9,
    RandomEquipByCategory = 13,
    RandomEquipByFunc = 14,
    RandomSameAvatar = 15,
    SpecificAvatarWithEquip = 16,
    SpecificAvatarWithRandomEquip = 17,
    SpotLightReplaceCnt = 18,
    Augment = 19,
    SpotLightFreeRefreshCnt = 20,
    TrailblazeShopCoin = 21,
    ElationGoods = 22,
    GlobalHp = 23,
    ElationItem = 24,
    AllAvatarByRarity = 25,
}
