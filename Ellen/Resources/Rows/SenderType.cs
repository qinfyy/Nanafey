// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum SenderType : int
{
    None = 0,
    NPC = 1,
    Player = 2,
    PlayerAuto = 3,
    System = 4,
}
