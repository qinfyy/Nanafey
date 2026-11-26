// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum RaidRecoverType : int
{
    Unknown = 0,
    RecoverHp = 1,
    RecoverMp = 2,
    ResetMp = 3,
    RecoverSp = 4,
    ResetSp = 5,
    RecoverHalfSp = 6,
}
