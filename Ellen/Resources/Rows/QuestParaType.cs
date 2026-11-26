// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum QuestParaType : int
{
    Unknown = 0,
    NoPara = 1,
    Equal = 2,
    Greater = 3,
    GreaterEqual = 4,
    Less = 5,
    LessEqual = 6,
    ListContain = 7,
    IntEqualListContain = 8,
    IntContainListContain = 9,
    EqualOrZeroAny = 10,
    ListContainList = 11,
}
