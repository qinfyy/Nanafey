// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_FaceTo : SOTaskConfig
{
    [HsrField(Order = 1)] public SO_FaceToPositionType PositionType;
    [HsrField(Order = 2)] public uint AnchorGroupId;
    [HsrField(Order = 3)] public uint AnchorPointId;
    [HsrField(Order = 4)] public uint EntityInstanceId;
}
