// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MainMissionSubType : int
{
    Story = 0,
    Game = 1,
    System = 2,
    Activity = 3,
    Rogue = 4,
    World = 5,
    Endmost = 6,
}
