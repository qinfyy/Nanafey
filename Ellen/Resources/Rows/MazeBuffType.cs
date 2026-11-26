// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MazeBuffType : int
{
    None = 0,
    Character = 1,
    Team = 2,
    Level = 3,
    CharacterKeepScene = 4,
    TeamKeepScene = 5,
    LevelKeepScene = 6,
}
