// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MapEntryType : int
{
    Unknown = 0,
    Town = 1,
    Mission = 2,
    Explore = 3,
}
