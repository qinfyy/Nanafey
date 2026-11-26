// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LittleGameLevelVarBinding
{
    [HsrField(Order = 0)] public string LevelVarName = "";
    [HsrField(Order = 1)] public LittleGameLevelVarBindingType BindingType;
    [HsrField(Order = 2)] public short ShortValue;
    [HsrField(Order = 3)] public LGameEntityRef? EntityRefValue;
    [HsrField(Order = 4)] public LevelEntityRef? LevelEntityRefValue;
    [HsrField(Order = 5)] public string GroupPropertyName = "";
    [HsrField(Order = 6)] public LittleGameLevelVarBindingExtraInfo? ExtraInfo;
}
