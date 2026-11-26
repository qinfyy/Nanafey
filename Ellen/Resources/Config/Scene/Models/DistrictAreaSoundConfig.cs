// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class DistrictAreaSoundConfig
{
    [HsrField(Order = 0)] public string PlayEventName = "";
    [HsrField(Order = 1)] public float PlayEventCD;
    [HsrField(Order = 2)] public string StopEventName = "";
    [HsrField(Order = 3)] public float StopEventCD;
    [HsrField(Order = 4)] public DistrictAreaSoundTransform[] TransformList = [];
    [HsrField(Order = 5)] public uint SoundAttenuationConfigID;
}
