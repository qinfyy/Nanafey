// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class DistrictAudioRTPCConfig
{
    [HsrField(Order = 0)] public string RTPCName = "";
    [HsrField(Order = 1)] public float RTPCValue;
    [HsrField(Order = 2)] public bool IsRandom;
    [HsrField(Order = 3)] public float RandomFrequncy = 5.0f;
    [HsrField(Order = 4)] public float RTPCRangeMin;
    [HsrField(Order = 5)] public float RTPCRangeMax;
}
