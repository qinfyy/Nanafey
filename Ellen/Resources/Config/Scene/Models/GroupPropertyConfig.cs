// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class GroupPropertyConfig
{
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public string Name = "";
    [HsrField(Order = 2)] public GroupPropertySide Side;
    [HsrField(Order = 3)] public short DefaultValue;
    [HsrField(Order = 4)] public short MaxValue;
    [HsrField(Order = 5)] public short MinValue;
}
