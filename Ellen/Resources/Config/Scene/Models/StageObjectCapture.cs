// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class StageObjectCapture
{
    [HsrField(Order = 0)] public string BlockAlias = "";
    [HsrField(Order = 1)] public string PrefabAlias = "";
    [HsrField(Order = 2)] public bool UseOverridePos = true;
    [HsrField(Order = 3)] public bool ResetAnimatorWhenReload;
    [HsrField(Order = 4)] public bool IsLightWeight;
}
