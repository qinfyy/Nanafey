// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MazeBuffUseType : int
{
    None = 0,
    TriggerBattle = 1,
    AddBattleBuff = 2,
    SummonUnit = 3,
    Special = 4,
    TriggerBattleIgnoreWeakness = 5,
    AddBattleBuffIgnoreWeakness = 6,
}
