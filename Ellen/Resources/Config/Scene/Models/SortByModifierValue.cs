// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SortByModifierValue : BaseSortConfig
{
    [HsrField(Order = 0)] public SortRuleType SortRule = (SortRuleType)1;
    [HsrField(Order = 1)] public ResolveMultiValueType ResolveType;
    [HsrField(Order = 2)] public string ModifierName = "";
    [HsrField(Order = 3)] public ModifierValueType ValueType = (ModifierValueType)1;
    [HsrField(Order = 4)] public TargetEvaluator? ModifierCaster;
}
