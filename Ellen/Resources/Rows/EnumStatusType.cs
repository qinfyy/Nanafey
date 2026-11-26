// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum EnumStatusType : int
{
    Unknown = 0,
    Buff = 1,
    Debuff = 2,
    Other = 3,
}
