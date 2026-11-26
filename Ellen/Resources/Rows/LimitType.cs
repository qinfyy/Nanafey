// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum LimitType : int
{
    Null = 0,
    Level = 1,
    MainMission = 3,
    EventMission = 4,
    WorldLevel = 5,
    PreGoods = 6,
    HasNoRefreshGoods = 7,
    SubMission = 8,
    ItemNum = 9,
    EquipmentRankUpNum = 10,
    AvatarNum = 11,
    FinishQuest = 12,
    MinCurrencyRemain = 13,
    GiftLimit = 14,
    Gender = 15,
}
