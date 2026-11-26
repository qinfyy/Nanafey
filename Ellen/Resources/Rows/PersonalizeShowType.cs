// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum PersonalizeShowType : int
{
    None = 0,
    Always = 1,
    AfterStart = 2,
    InSchedule = 3,
    UnlockedOnly = 4,
}
