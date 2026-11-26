// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ItemRarity : int
{
    Unknown = 0,
    Normal = 1,
    NotNormal = 2,
    Rare = 3,
    VeryRare = 4,
    SuperRare = 5,
}
