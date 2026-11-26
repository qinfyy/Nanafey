// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum AttackDamageType : int
{
    Unknow = 0,
    Physical = 1,
    Fire = 2,
    Ice = 4,
    Thunder = 8,
    Wind = 16,
    Quantum = 32,
    Imaginary = 64,
    Heal = 128,
    AllType = 255,
}
