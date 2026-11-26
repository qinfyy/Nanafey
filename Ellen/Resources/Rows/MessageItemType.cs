// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MessageItemType : int
{
    None = 0,
    Text = 1,
    Image = 2,
    Sticker = 3,
    Raid = 4,
    Video = 5,
    Link = 6,
}
