// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GridFightNodeType : int
{
    GridFightNodeNone = 0,
    Monster = 1,
    CampMonster = 2,
    EliteBranch = 3,
    Boss = 4,
    Supply = 5,
}
