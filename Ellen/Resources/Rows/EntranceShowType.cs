// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum EntranceShowType : int
{
    None = 0,
    InBPSchedule = 1,
    HasActivity = 2,
    PlayerReturnActivityOpen = 3,
}
