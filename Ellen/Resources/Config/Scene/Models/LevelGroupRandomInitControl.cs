// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelGroupRandomInitControl
{
    [HsrField(Order = 0)] public uint ControlID;
    [HsrField(Order = 1)] public float Weight;
    [HsrField(Order = 2)] public uint[] NPCIDList = [];
    [HsrField(Order = 3)] public uint[] PropIDList = [];
    [HsrField(Order = 4)] public uint[] CrowdIDList = [];
}
