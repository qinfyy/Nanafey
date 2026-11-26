// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ItemMainType : int
{
    Unknown = 0,
    Virtual = 1,
    AvatarCard = 2,
    Equipment = 3,
    Relic = 4,
    Usable = 5,
    Material = 6,
    Mission = 7,
    Display = 8,
    Pet = 9,
}
