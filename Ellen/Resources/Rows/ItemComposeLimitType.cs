// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ItemComposeLimitType : int
{
    Unknown = 0,
    NotLimit = 1,
    Daily = 2,
    Weekly = 3,
    Monthly = 4,
    ModuleId = 5,
}
