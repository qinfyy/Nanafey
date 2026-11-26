// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum RaidTagType : int
{
    None = 0,
    NormalRaid = 1,
    HardRaid = 2,
    Hardest = 3,
}
