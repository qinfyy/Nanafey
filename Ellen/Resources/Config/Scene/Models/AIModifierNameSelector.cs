// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class AIModifierNameSelector : AISelector
{
    [HsrField(Order = 0)] public string ModifierName = "";
    [HsrField(Order = 1)] public bool InverseResultFlag;
    [HsrField(Order = 2)] public TargetEvaluator? ModifierCaster;
    [HsrField(Order = 3)] public DynamicFloat? MaxNumber;
    [HsrField(Order = 4)] public SortByModifierValue? SortConfig;
    [HsrField(Order = 5)] public bool RandomWhenEquals;
}
