// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MultiPlayerGameMode : int
{
    NONE = 0,
    MATCH3 = 1,
    MARBLE = 2,
    MATCH3_SOLO = 3,
    MATCH3_ROYALE = 4,
    MARBLE_MAINSUB = 5,
    DICE_COMBAT = 7,
    DICE_COMBAT_V2 = 8,
    MARBLE_COOP_BOSS = 9,
}
