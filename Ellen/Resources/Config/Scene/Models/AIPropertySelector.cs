// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class AIPropertySelector : AISelector
{
    [HsrField(Order = 0)] public AICompareStrategy PropertyStrategy;
    [HsrField(Order = 1)] public AbilityProperty Property;
    [HsrField(Order = 2)] public CompareType CompareType;
    [HsrField(Order = 3)] public HsrFixPoint CompareValue;
    [HsrField(Order = 4)] public HsrFixPoint CompareRatio;
    [HsrField(Order = 5)] public bool InverseResultFlag;
}
