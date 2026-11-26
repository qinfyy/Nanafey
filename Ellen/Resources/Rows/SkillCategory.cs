// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum SkillCategory : int
{
    None = 0,
    Normal = 1,
    Skill = 2,
    Ultra = 3,
    Passive = 4,
    Maze = 5,
    Servant = 6,
    ServantPassive = 7,
    Elation = 8,
    Assist = 9,
    SeriesElation = 10,
    Aeon = 11,
}
