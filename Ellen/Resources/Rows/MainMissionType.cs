// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MainMissionType : int
{
    None = 0,
    Main = 1,
    Branch = 2,
    Daily = 3,
    Rogue = 4,
    Raid = 5,
    Companion = 6,
    Gap = 7,
}
