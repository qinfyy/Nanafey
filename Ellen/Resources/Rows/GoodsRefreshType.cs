// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GoodsRefreshType : int
{
    None = 0,
    DAILY = 1,
    WEEK = 2,
    MONTH = 3,
    ROGUE = 4,
    CYCLE = 5,
}
