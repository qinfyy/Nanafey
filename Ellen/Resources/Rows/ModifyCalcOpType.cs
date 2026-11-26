// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ModifyCalcOpType : int
{
    Set = 1,
    Add = 2,
    Mul = 3,
}
