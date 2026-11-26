// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum StoryBlackType : int
{
    None = 0,
    Full = 1,
    NoPre = 2,
    NoPost = 3,
    NoPrePost = 4,
}
