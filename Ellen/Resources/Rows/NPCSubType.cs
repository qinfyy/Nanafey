// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum NPCSubType : int
{
    Normal = 0,
    Avatar = 1,
    Monster = 2,
    Special = 3,
    PlayerAvatar = 4,
}
