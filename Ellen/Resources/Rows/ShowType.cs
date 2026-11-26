// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ShowType : int
{
    Always = 0,
    ShowAfterFinish = 1,
    NotShow = 4,
    HiddenDesc = 5,
}
