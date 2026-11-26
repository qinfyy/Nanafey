// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class PropTagBindTimeRewindControllerComponent : PropTagComponent
{
    [HsrField(Order = 1)] public uint[] ControlPropIDs = [];
    [HsrField(Order = 2)] public uint OpenDistrictID;
    [HsrField(Order = 3)] public uint EffectDistrictID;
    [HsrField(Order = 4)] public float ScanEffRange = 10.0f;
    [HsrField(Order = 5)] public bool StateChangeCutInSpreadEff;
}
