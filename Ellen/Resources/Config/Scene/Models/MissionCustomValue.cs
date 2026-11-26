// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class MissionCustomValue
{
    [HsrField(Order = 0)] public uint Index;
    [HsrField(Order = 1)] public string Name = "";
    [HsrField(Order = 2)] public MissionCustomValueType Type;
    [HsrField(Order = 3)] public uint DisplayValue;
    [HsrField(Order = 4)] public bool isLocal;
    [HsrField(Order = 5)] public bool isRange;
    [HsrField(Order = 6)] public uint[] ValidValueParamList = [];
}
