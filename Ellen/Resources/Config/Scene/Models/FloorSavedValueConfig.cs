// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class FloorSavedValueConfig
{
    [HsrField(Order = 0)] public ushort ID;
    [HsrField(Order = 1)] public bool IsDelete;
    [HsrField(Order = 2)] public string Name = "";
    [HsrField(Order = 3)] public short DefaultValue;
    [HsrField(Order = 4)] public short[] AllowedValues = [];
    [HsrField(Order = 5)] public short MaxValue;
    [HsrField(Order = 6)] public short MinValue;
}
