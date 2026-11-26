// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelNavNodeConditionInfo
{
    [HsrField(Order = 0)] public LevelNavNodeInnerConditionType Type;
    [HsrField(Order = 1)] public string Name = "";
    [HsrField(Order = 2)] public CompareType CompareType;
    [HsrField(Order = 3)] public int Value;
    [HsrField(Order = 4)] public PropState PropState;
}
