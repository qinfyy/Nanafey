// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum UpgradeAvatarSubRelicType : int
{
    None = 0,
    Base = 1,
    LowSpeed = 2,
    HighSpeed = 3,
    HighAttack = 4,
    HighDefence = 5,
    HighHP = 6,
    HighBreakDamage = 7,
    DOT = 8,
}
